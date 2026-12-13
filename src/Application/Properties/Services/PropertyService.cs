using StayHere.Application.Categories.Services;
using StayHere.Application.Common.Interfaces;
using StayHere.Application.Properties.Models;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Application.Properties.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISubcategoryRepository _subcategoryRepository;
    private readonly IUnitTypeRepository _unitTypeRepository;
    private readonly ClassificationResolver _classification;

    public PropertyService(
        IPropertyRepository propertyRepository,
        IListingRepository listingRepository,
        ICategoryRepository categoryRepository,
        ISubcategoryRepository subcategoryRepository,
        IUnitTypeRepository unitTypeRepository)
    {
        _propertyRepository = propertyRepository;
        _listingRepository = listingRepository;
        _categoryRepository = categoryRepository;
        _subcategoryRepository = subcategoryRepository;
        _unitTypeRepository = unitTypeRepository;
        _classification = new ClassificationResolver(categoryRepository, subcategoryRepository, unitTypeRepository);
    }

    public async Task<PropertyDto> CreatePropertyAsync(Guid ownerId, CreatePropertyRequest request)
    {
        var classification = await _classification.ResolveAsync(
            new Classification(request.CategoryId, request.SubcategoryId, null), requireUnitType: false);

        var property = new Property
        {
            Id = Guid.NewGuid(),
            BuildingName = request.BuildingName,
            Description = request.Description,
            TotalUnits = request.TotalUnits,
            TotalFloors = request.TotalFloors,
            YearBuilt = request.YearBuilt,
            PrimaryImageUrl = request.PrimaryImageUrl,
            Images = request.Images ?? new List<string>(),
            SharedAmenities = request.SharedAmenities ?? [],
            Rules = request.Rules?.Select(r => new HouseRule(r.Type, r.Description)).ToList() ?? [],
            StructuredImages = MapToPropertyImages(request.StructuredImages),
            Location = new PropertyLocation(
                request.Location.Country,
                request.Location.County,
                request.Location.City,
                request.Location.Suburb,
                request.Location.Street,
                request.Location.Latitude,
                request.Location.Longitude
            ),
            OwnerId = ownerId,
            CategoryId = classification.CategoryId,
            SubcategoryId = classification.SubcategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _propertyRepository.CreateWithGeneratedCodeAsync(property);
        return await MapToDtoAsync(property);
    }

    public async Task<PropertyDto?> GetPropertyByIdAsync(Guid id)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        return property == null ? null : await MapToDtoAsync(property);
    }

    public async Task<PropertyDto?> GetPropertyByCodeAsync(string propertyCode)
    {
        var property = await _propertyRepository.GetByPropertyCodeAsync(propertyCode);
        return property == null ? null : await MapToDtoAsync(property);
    }

    public async Task<PaginatedResult<PropertyListDto>> GetAllPropertiesAsync(int page = 1, int pageSize = 20)
    {
        var properties = await _propertyRepository.GetAllAsync(page, pageSize);
        var totalCount = await _propertyRepository.GetTotalCountAsync();
        return await CreatePaginatedResultAsync(properties, totalCount, page, pageSize);
    }

    public async Task<PaginatedResult<PropertyListDto>> GetPropertiesByOwnerAsync(Guid ownerId, int page = 1, int pageSize = 20)
    {
        var properties = await _propertyRepository.GetByOwnerIdAsync(ownerId);
        var list = properties.ToList();
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize);
        return await CreatePaginatedResultAsync(paged, list.Count, page, pageSize);
    }

    public async Task<PropertyDto?> UpdatePropertyAsync(Guid id, Guid requesterId, UpdatePropertyRequest request)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        if (property == null) return null;

        if (property.OwnerId != requesterId)
            throw new UnauthorizedAccessException("You don't have permission to update this property");

        if (request.BuildingName != null) property.BuildingName = request.BuildingName;
        if (request.Description != null) property.Description = request.Description;
        if (request.TotalUnits.HasValue) property.TotalUnits = request.TotalUnits.Value;
        if (request.TotalFloors.HasValue) property.TotalFloors = request.TotalFloors.Value;
        if (request.YearBuilt.HasValue) property.YearBuilt = request.YearBuilt.Value;
        if (request.PrimaryImageUrl != null) property.PrimaryImageUrl = request.PrimaryImageUrl;
        if (request.Images != null) property.Images = request.Images;
        if (request.SharedAmenities != null) property.SharedAmenities = request.SharedAmenities;
        if (request.Rules != null) property.Rules = request.Rules.Select(r => new HouseRule(r.Type, r.Description)).ToList();
        if (request.StructuredImages != null) property.StructuredImages = MapToPropertyImages(request.StructuredImages);
        var classificationChanged = false;
        if (request.CategoryId.HasValue || request.SubcategoryId.HasValue)
        {
            var classification = await _classification.ResolveAsync(
                new Classification(request.CategoryId, request.SubcategoryId, null), requireUnitType: false);
            classificationChanged = classification.CategoryId != property.CategoryId || classification.SubcategoryId != property.SubcategoryId;
            property.CategoryId = classification.CategoryId;
            property.SubcategoryId = classification.SubcategoryId;
        }
        bool coordsChanged = false;
        if (request.Location != null)
        {
            coordsChanged =
                request.Location.Latitude != property.Location.Latitude ||
                request.Location.Longitude != property.Location.Longitude;

            property.Location = new PropertyLocation(
                request.Location.Country,
                request.Location.County,
                request.Location.City,
                request.Location.Suburb,
                request.Location.Street,
                request.Location.Latitude,
                request.Location.Longitude
            );
        }
        property.UpdatedAt = DateTime.UtcNow;

        await _propertyRepository.UpdateAsync(property);

        // Listings inherit coordinates and category/subcategory from their property. A unit type
        // that no longer belongs to the new subcategory is cleared so the owner re-picks it.
        if (coordsChanged || classificationChanged)
        {
            var listings = await _listingRepository.GetByPropertyIdAsync(id);
            foreach (var listing in listings)
            {
                if (coordsChanged)
                {
                    listing.Location = listing.Location with
                    {
                        Latitude = request.Location!.Latitude,
                        Longitude = request.Location!.Longitude,
                    };
                }
                if (classificationChanged)
                {
                    listing.CategoryId = property.CategoryId;
                    listing.SubcategoryId = property.SubcategoryId;
                    if (listing.UnitTypeId.HasValue)
                    {
                        var unitType = await _unitTypeRepository.GetByIdAsync(listing.UnitTypeId.Value);
                        if (unitType?.SubcategoryId != property.SubcategoryId)
                            listing.UnitTypeId = null;
                    }
                }
                listing.UpdatedAt = DateTime.UtcNow;
                await _listingRepository.UpdateAsync(listing);
            }
        }

        return await MapToDtoAsync(property);
    }

    public async Task<bool> DeletePropertyAsync(Guid id, Guid requesterId)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        if (property == null) return false;

        if (property.OwnerId != requesterId)
            throw new UnauthorizedAccessException("Only the owner can delete a property");

        await _propertyRepository.DeleteAsync(id);
        return true;
    }

    private async Task<PropertyDto> MapToDtoAsync(Property property)
    {
        var (categories, subcategories) = await LoadNamesAsync(new[] { property });
        return MapToDto(property, categories, subcategories);
    }

    private async Task<(IReadOnlyDictionary<Guid, string>, IReadOnlyDictionary<Guid, string>)> LoadNamesAsync(IReadOnlyCollection<Property> properties)
    {
        var cats = await _categoryRepository.GetByIdsAsync(properties.Where(p => p.CategoryId.HasValue).Select(p => p.CategoryId!.Value));
        var subs = await _subcategoryRepository.GetByIdsAsync(properties.Where(p => p.SubcategoryId.HasValue).Select(p => p.SubcategoryId!.Value));
        return (cats.ToDictionary(kv => kv.Key, kv => kv.Value.Name), subs.ToDictionary(kv => kv.Key, kv => kv.Value.Name));
    }

    private static ListingCategoryDto? Named(IReadOnlyDictionary<Guid, string> names, Guid? id) =>
        id.HasValue && names.TryGetValue(id.Value, out var name) ? new ListingCategoryDto(id.Value, name) : null;

    private static PropertyDto MapToDto(Property property, IReadOnlyDictionary<Guid, string> categories, IReadOnlyDictionary<Guid, string> subcategories)
    {
        return new PropertyDto(
            property.Id,
            property.PropertyCode,
            property.BuildingName,
            property.Description,
            property.TotalUnits,
            property.TotalFloors,
            new LocationDto(
                property.Location.Country,
                property.Location.County,
                property.Location.City,
                property.Location.Suburb,
                property.Location.Street,
                property.Location.Latitude,
                property.Location.Longitude
            ),
            property.OwnerId,
            property.CreatedAt,
            property.UpdatedAt,
            property.PrimaryImageUrl,
            property.Images,
            property.YearBuilt,
            property.SharedAmenities,
            property.Rules.Select(r => new HouseRuleDto(r.Type, r.Description)).ToList(),
            new PropertyImagesDto(
                property.StructuredImages.Exterior,
                property.StructuredImages.CommonAreas,
                property.StructuredImages.Other
            ),
            Named(categories, property.CategoryId),
            Named(subcategories, property.SubcategoryId)
        );
    }

    private static PropertyListDto MapToListDto(Property property, IReadOnlyDictionary<Guid, string> categories, IReadOnlyDictionary<Guid, string> subcategories)
    {
        return new PropertyListDto(
            property.Id,
            property.PropertyCode,
            property.BuildingName,
            property.TotalUnits,
            property.TotalFloors,
            property.Location.City,
            property.Location.County,
            property.PrimaryImageUrl,
            property.Location.Latitude,
            property.Location.Longitude,
            property.YearBuilt,
            Named(categories, property.CategoryId),
            Named(subcategories, property.SubcategoryId)
        );
    }

    private static PropertyImages MapToPropertyImages(PropertyImagesDto? dto)
    {
        if (dto == null) return PropertyImages.Empty();
        return new PropertyImages(
            dto.Exterior ?? [],
            dto.CommonAreas ?? [],
            dto.Other ?? []
        );
    }

    private async Task<PaginatedResult<PropertyListDto>> CreatePaginatedResultAsync(
        IEnumerable<Property> properties, int totalCount, int page, int pageSize)
    {
        var list = properties.ToList();
        var (categories, subcategories) = await LoadNamesAsync(list);
        var items = list.Select(p => MapToListDto(p, categories, subcategories));
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PaginatedResult<PropertyListDto>(items, totalCount, page, pageSize, totalPages);
    }
}
