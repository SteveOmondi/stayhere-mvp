using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StayHere.Application.AiAgent.Services;
using StayHere.Application.Categories;
using StayHere.Application.Categories.Services;
using StayHere.Application.Common.Interfaces;
using StayHere.Application.Properties.Models;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Application.Properties.Services;

public class ListingService : IListingService
{
    public const int MaxListingImages = 15;

    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IPropertyTermsRepository _termsRepository;
    private readonly IEmbeddingService _embeddingService;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISubcategoryRepository _subcategoryRepository;
    private readonly IUnitTypeRepository _unitTypeRepository;
    private readonly ClassificationResolver _classification;
    private readonly ILogger<ListingService> _logger;
    private readonly string _platformPaybill;

    public ListingService(
        IListingRepository listingRepository,
        IPropertyRepository propertyRepository,
        IPropertyTermsRepository termsRepository,
        IEmbeddingService embeddingService,
        ICategoryRepository categoryRepository,
        ISubcategoryRepository subcategoryRepository,
        IUnitTypeRepository unitTypeRepository,
        ILogger<ListingService> logger,
        IConfiguration configuration)
    {
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _termsRepository = termsRepository;
        _embeddingService = embeddingService;
        _categoryRepository = categoryRepository;
        _subcategoryRepository = subcategoryRepository;
        _unitTypeRepository = unitTypeRepository;
        _classification = new ClassificationResolver(categoryRepository, subcategoryRepository, unitTypeRepository);
        _logger = logger;
        // Same config key StkPushFunctions/C2bFunctions' MpesaOptions binds from - read
        // directly here (rather than referencing PaymentsService's MpesaOptions type) since
        // this is a different Function App/project and this is just a non-secret display
        // value every paying tenant already sees on the M-Pesa prompt.
        _platformPaybill = configuration["Mpesa:ShortCode"] ?? "174379";
    }

    private static List<string> NormalizeListingImages(IReadOnlyList<string>? images)
    {
        var list = images?
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .ToList() ?? new List<string>();
        if (list.Count > MaxListingImages)
            throw new ArgumentException($"At most {MaxListingImages} images are allowed per listing.");
        return list;
    }

    public async Task<ListingResponseDto> CreateListingAsync(Guid ownerId, CreateListingRequest request)
    {
        var property = await _propertyRepository.GetByIdAsync(request.PropertyId);
        if (property == null)
            throw new ArgumentException("Property not found", nameof(request.PropertyId));
        if (property.OwnerId != ownerId)
            throw new UnauthorizedAccessException("You don't own this property");

        var location = request.Location ?? new LocationDto(
            property.Location.Country,
            property.Location.County,
            property.Location.City,
            property.Location.Suburb,
            property.Location.Street,
            property.Location.Latitude,
            property.Location.Longitude
        );

        // Inherit shared amenities from property, merging with any request-specific ones
        var amenities = request.Amenities ?? new List<string>();
        if (property.SharedAmenities.Count > 0)
        {
            var merged = property.SharedAmenities.Union(amenities).ToList();
            amenities = merged;
        }

        var classification = await ResolveListingClassificationAsync(request.CategoryId, request.SubcategoryId, request.UnitTypeId, property);
        var listingTypeValue = ParseListingType(request.ListingType);
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            PropertyId = request.PropertyId,
            UnitNumber = request.UnitNumber,
            FloorNumber = request.FloorNumber,
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            PriceCurrency = request.PriceCurrency ?? "KES",
            PropertyType = await ResolvePropertyTypeAsync(request.PropertyType, classification, PropertyType.Apartment),
            ListingType = listingTypeValue,
            Tenure = ResolveTenureForCreate(listingTypeValue, request.Tenure),
            Bedrooms = request.Bedrooms,
            Bathrooms = request.Bathrooms,
            IsFurnished = request.IsFurnished,
            Location = new PropertyLocation(location.Country, location.County, location.City, location.Suburb, location.Street, location.Latitude, location.Longitude),
            Amenities = amenities,
            PrimaryImageUrl = request.PrimaryImageUrl,
            Images = NormalizeListingImages(request.Images),
            StructuredImages = MapToListingImages(request.StructuredImages),
            FloorPlan = MapToFloorPlan(request.FloorPlan),
            SizeSqft = request.SizeSqft,
            YearBuilt = request.YearBuilt,
            Developer = request.Developer,
            AvailabilityStatus = AvailabilityStatus.Available,
            Owner = request.Owner != null
                ? new PropertyContact(request.Owner.Name, request.Owner.Phone, request.Owner.Email)
                : new PropertyContact(string.Empty, string.Empty, null),
            Agent = request.Agent != null ? new PropertyContact(request.Agent.Name, request.Agent.Phone, request.Agent.Email) : null,
            OwnerId = ownerId,
            AgentId = null,
            CaretakerId = null,
            ListedDate = DateTime.UtcNow,
            Views = 0,
            Rating = 0,
            RatingCount = 0,
            IsFeatured = false,
            RecommendedScore = 0,
            CategoryId = classification.CategoryId,
            SubcategoryId = classification.SubcategoryId,
            UnitTypeId = classification.UnitTypeId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _listingRepository.CreateWithGeneratedCodeAsync(listing, property.PropertyCode);
        await TryComputeAndPersistEmbeddingAsync(listing);
        return await MapToResponseAsync(listing, property);
    }

    public async Task<ListingResponseDto> CreateListingFromPropertyAsync(Guid propertyId, Guid ownerId, CreateListingFromPropertyRequest request)
    {
        var property = await _propertyRepository.GetByIdAsync(propertyId);
        if (property == null)
            throw new ArgumentException("Property not found", nameof(propertyId));
        if (property.OwnerId != ownerId)
            throw new UnauthorizedAccessException("You don't own this property");

        var location = request.Location ?? new LocationDto(
            property.Location.Country,
            property.Location.County,
            property.Location.City,
            property.Location.Suburb,
            property.Location.Street,
            property.Location.Latitude,
            property.Location.Longitude
        );

        var amenities = request.Amenities ?? new List<string>();
        if (property.SharedAmenities.Count > 0)
        {
            amenities = property.SharedAmenities.Union(amenities).ToList();
        }

        var classification = await ResolveListingClassificationAsync(request.CategoryId, request.SubcategoryId, request.UnitTypeId, property);
        var listingTypeValue = ParseListingType(request.ListingType);
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            PropertyId = propertyId,
            UnitNumber = request.UnitNumber,
            FloorNumber = request.FloorNumber,
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            PriceCurrency = request.PriceCurrency ?? "KES",
            PropertyType = await ResolvePropertyTypeAsync(request.PropertyType, classification, PropertyType.Apartment),
            ListingType = listingTypeValue,
            Tenure = ResolveTenureForCreate(listingTypeValue, request.Tenure),
            Bedrooms = request.Bedrooms,
            Bathrooms = request.Bathrooms,
            IsFurnished = request.IsFurnished,
            Location = new PropertyLocation(location.Country, location.County, location.City, location.Suburb, location.Street, location.Latitude, location.Longitude),
            Amenities = amenities,
            PrimaryImageUrl = request.PrimaryImageUrl,
            Images = NormalizeListingImages(request.Images),
            StructuredImages = MapToListingImages(request.StructuredImages),
            FloorPlan = MapToFloorPlan(request.FloorPlan),
            SizeSqft = request.SizeSqft,
            YearBuilt = request.YearBuilt,
            Developer = request.Developer,
            AvailabilityStatus = AvailabilityStatus.Available,
            Owner = request.Owner != null
                ? new PropertyContact(request.Owner.Name, request.Owner.Phone, request.Owner.Email)
                : new PropertyContact(string.Empty, string.Empty, null),
            Agent = request.Agent != null ? new PropertyContact(request.Agent.Name, request.Agent.Phone, request.Agent.Email) : null,
            OwnerId = ownerId,
            AgentId = null,
            CaretakerId = null,
            ListedDate = DateTime.UtcNow,
            Views = 0,
            Rating = 0,
            RatingCount = 0,
            IsFeatured = false,
            RecommendedScore = 0,
            CategoryId = classification.CategoryId,
            SubcategoryId = classification.SubcategoryId,
            UnitTypeId = classification.UnitTypeId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _listingRepository.CreateWithGeneratedCodeAsync(listing, property.PropertyCode);
        await TryComputeAndPersistEmbeddingAsync(listing);
        return await MapToResponseAsync(listing, property);
    }

    public async Task<ListingResponseDto?> GetListingByIdAsync(Guid id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        return listing == null ? null : await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> GetListingByCodeAsync(string listingCode)
    {
        var listing = await _listingRepository.GetByListingCodeAsync(listingCode);
        return listing == null ? null : await MapToResponseAsync(listing);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetAllListingsAsync(int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetAllAsync(page, pageSize);
        var totalCount = await _listingRepository.GetTotalCountAsync();
        return await CreatePaginatedResponseAsync(listings, totalCount, page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByPropertyIdAsync(Guid propertyId, int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetByPropertyIdAsync(propertyId);
        var list = listings.ToList();
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize);
        return await CreatePaginatedResponseAsync(paged, list.Count, page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByOwnerAsync(Guid ownerId, int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetByOwnerIdAsync(ownerId);
        var list = listings.ToList();
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize);
        return await CreatePaginatedResponseAsync(paged, list.Count, page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByAgentAsync(Guid agentId, int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetByAgentIdAsync(agentId);
        var list = listings.ToList();
        var paged = list.Skip((page - 1) * pageSize).Take(pageSize);
        return await CreatePaginatedResponseAsync(paged, list.Count, page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByCityAsync(string city, int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetByCityAsync(city, page, pageSize);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByCountyAsync(string county, int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetByCountyAsync(county, page, pageSize);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByElasticLocationAsync(string location, int page = 1, int pageSize = 20)
    {
        var criteria = new ListingSearchCriteria
        {
            LocationText = TrimOrNull(location),
            Page = page,
            PageSize = pageSize,
            SortDescending = true
        };
        var listings = await _listingRepository.SearchAsync(criteria);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByTypeAsync(string propertyType, int page = 1, int pageSize = 20)
    {
        var type = ParsePropertyType(propertyType);
        var listings = await _listingRepository.GetByPropertyTypeAsync(type, page, pageSize);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetListingsByListingTypeAsync(string listingType, int page = 1, int pageSize = 20)
    {
        var type = ParseListingType(listingType);
        var listings = await _listingRepository.GetByListingTypeAsync(type, page, pageSize);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    public async Task<IEnumerable<ListingResponseDto>> GetFeaturedListingsAsync(int limit = 10)
    {
        var listings = await _listingRepository.GetFeaturedAsync(limit);
        var result = await CreatePaginatedResponseAsync(listings, 0, 1, int.MaxValue);
        return result.Items;
    }

    public async Task<PaginatedResult<ListingResponseDto>> GetAvailableListingsAsync(int page = 1, int pageSize = 20)
    {
        var listings = await _listingRepository.GetAvailableAsync(page, pageSize);
        return await CreatePaginatedResponseAsync(listings, listings.Count(), page, pageSize);
    }

    /// <summary>Fetch size used when free-text/amenity matching forces in-memory filtering (see
    /// <see cref="SearchListingsAsync"/>) - large enough to cover realistic result sets at MVP scale
    /// without needing a real DB-level amenity column (Amenities is a JSON-text column; EF can't
    /// translate a LINQ predicate over it into SQL).</summary>
    private const int SemanticSearchFetchSize = 1000;

    public async Task<PaginatedResult<ListingResponseDto>> SearchListingsAsync(ListingSearchRequest request)
    {
        // Free-text box input ("two bedroom with a swimming pool in westlands") is parsed into the
        // same structured signals the filter UI produces - explicit structured fields always win so
        // a user's actual filter selection is never silently overridden by a looser text guess.
        var intent = string.IsNullOrWhiteSpace(request.Query)
            ? null
            : ListingQueryIntentExtractor.Extract(request.Query);

        var amenityText = string.Join(", ", new[] { request.Amenity, intent?.AmenityKeywords }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        var criteria = new ListingSearchCriteria
        {
            PropertyId = request.PropertyId,
            City = request.City,
            County = request.County,
            Country = request.Country,
            Suburb = request.Suburb,
            Street = request.Street,
            LocationText = TrimOrNull(request.Location) ?? intent?.Locations,
            PropertyType = string.IsNullOrEmpty(request.PropertyType) ? null : ParsePropertyType(request.PropertyType),
            ListingType = string.IsNullOrEmpty(request.ListingType) ? null : ParseListingType(request.ListingType),
            Tenure = ParseTenure(request.Tenure),
            MinPrice = request.MinPrice ?? intent?.MinPrice,
            MaxPrice = request.MaxPrice ?? intent?.MaxPrice,
            MinBedrooms = request.MinBedrooms ?? intent?.MinBedrooms,
            MaxBedrooms = request.MaxBedrooms ?? intent?.MaxBedrooms,
            MinBathrooms = request.MinBathrooms,
            IsFurnished = request.IsFurnished,
            AvailabilityStatus = string.IsNullOrEmpty(request.AvailabilityStatus) ? null : ParseAvailabilityStatus(request.AvailabilityStatus),
            IsFeatured = request.IsFeatured,
            CategoryId = request.CategoryId,
            SubcategoryId = request.SubcategoryId,
            UnitTypeId = request.UnitTypeId,
            Page = request.Page,
            PageSize = request.PageSize,
            SortBy = request.SortBy,
            SortDescending = request.SortDescending
        };

        if (string.IsNullOrWhiteSpace(amenityText))
        {
            var totalCount = await _listingRepository.GetSearchCountAsync(criteria);
            var listings = await _listingRepository.SearchAsync(criteria);
            return await CreatePaginatedResponseAsync(listings, totalCount, request.Page, request.PageSize);
        }

        // Amenity matching isn't SQL-translatable (Amenities is a JSON-text column), so fetch a broad
        // candidate set under every other filter and match amenities + paginate in memory instead.
        criteria.Page = 1;
        criteria.PageSize = SemanticSearchFetchSize;
        var candidates = (await _listingRepository.SearchAsync(criteria))
            .Where(l => ListingQueryIntentExtractor.MatchesAllAmenities(l, amenityText))
            .ToList();
        var page = candidates.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize);
        return await CreatePaginatedResponseAsync(page, candidates.Count, request.Page, request.PageSize);
    }

    public async Task<ListingResponseDto?> UpdateListingAsync(Guid id, Guid requesterId, UpdateListingRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != requesterId && listing.AgentId != requesterId)
            throw new UnauthorizedAccessException("You don't have permission to update this listing");

        if (request.Title != null) listing.Title = request.Title;
        if (request.Description != null) listing.Description = request.Description;
        if (request.Price.HasValue) listing.Price = request.Price.Value;
        if (request.PriceCurrency != null) listing.PriceCurrency = request.PriceCurrency;
        if (request.PropertyType != null) listing.PropertyType = ParsePropertyType(request.PropertyType);
        if (request.ListingType != null)
        {
            listing.ListingType = ParseListingType(request.ListingType);
            // Clear a stale Tenure if the listing moved to a type Tenure doesn't apply to (ShortStay/Lease).
            if (AllowedTenuresFor(listing.ListingType) == null) listing.Tenure = null;
        }
        if (request.Tenure != null) listing.Tenure = ResolveTenureForUpdate(listing.ListingType, request.Tenure);
        if (request.Bedrooms.HasValue) listing.Bedrooms = request.Bedrooms.Value;
        if (request.Bathrooms.HasValue) listing.Bathrooms = request.Bathrooms.Value;
        if (request.IsFurnished.HasValue) listing.IsFurnished = request.IsFurnished.Value;
        if (request.Location != null)
            listing.Location = new PropertyLocation(request.Location.Country, request.Location.County, request.Location.City, request.Location.Suburb, request.Location.Street, request.Location.Latitude, request.Location.Longitude);
        if (request.Amenities != null) listing.Amenities = request.Amenities;
        if (request.PrimaryImageUrl != null) listing.PrimaryImageUrl = request.PrimaryImageUrl;
        if (request.Images != null) listing.Images = NormalizeListingImages(request.Images);
        if (request.StructuredImages != null) listing.StructuredImages = MapToListingImages(request.StructuredImages);
        if (request.FloorPlan != null) listing.FloorPlan = MapToFloorPlan(request.FloorPlan);
        if (request.SizeSqft.HasValue) listing.SizeSqft = request.SizeSqft;
        if (request.YearBuilt.HasValue) listing.YearBuilt = request.YearBuilt;
        if (request.Developer != null) listing.Developer = request.Developer;
        if (request.AvailabilityStatus != null) listing.AvailabilityStatus = ParseAvailabilityStatus(request.AvailabilityStatus);
        if (request.Owner != null) listing.Owner = new PropertyContact(request.Owner.Name, request.Owner.Phone, request.Owner.Email);
        if (request.Agent != null) listing.Agent = new PropertyContact(request.Agent.Name, request.Agent.Phone, request.Agent.Email);
        if (request.IsFeatured.HasValue) listing.IsFeatured = request.IsFeatured.Value;
        if (request.RecommendedScore.HasValue) listing.RecommendedScore = request.RecommendedScore.Value;
        if (request.CategoryId.HasValue || request.SubcategoryId.HasValue || request.UnitTypeId.HasValue)
        {
            var parent = await _propertyRepository.GetByIdAsync(listing.PropertyId)
                         ?? throw new ArgumentException("Property not found");
            var classification = await ResolveListingClassificationAsync(request.CategoryId, request.SubcategoryId, request.UnitTypeId, parent);
            listing.CategoryId = classification.CategoryId;
            listing.SubcategoryId = classification.SubcategoryId;
            listing.UnitTypeId = classification.UnitTypeId;
            if (request.PropertyType == null)
                listing.PropertyType = await ResolvePropertyTypeAsync(null, classification, listing.PropertyType);
        }
        listing.UpdatedAt = DateTime.UtcNow;

        await TryComputeEmbeddingOnListingAsync(listing);
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> RegenerateListingEmbeddingAsync(Guid id, Guid requesterId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != requesterId && listing.AgentId != requesterId)
            throw new UnauthorizedAccessException("You don't have permission to update this listing");

        await TryComputeEmbeddingOnListingAsync(listing);
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> UpdateAvailabilityAsync(Guid id, Guid requesterId, UpdateAvailabilityRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != requesterId && listing.AgentId != requesterId)
            throw new UnauthorizedAccessException("You don't have permission to update this listing");
        listing.AvailabilityStatus = ParseAvailabilityStatus(request.AvailabilityStatus);
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> UpdateRatingAsync(Guid id, UpdateRatingRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        var totalRating = listing.Rating * listing.RatingCount;
        listing.RatingCount++;
        listing.Rating = (totalRating + request.NewRating) / listing.RatingCount;
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> IncrementViewsAsync(Guid id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        listing.Views++;
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> UpdateFeaturedStatusAsync(Guid id, UpdateFeaturedRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        listing.IsFeatured = request.IsFeatured;
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> AssignAgentAsync(Guid id, Guid ownerId, AssignAgentRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Only the owner can assign an agent");
        listing.AgentId = request.AgentId;
        listing.Agent = new PropertyContact(request.AgentName, request.AgentPhone, request.AgentEmail);
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> AssignCaretakerAsync(Guid id, Guid ownerId, AssignCaretakerRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Only the owner can assign a caretaker");
        listing.CaretakerId = request.CaretakerId;
        listing.Caretaker = new PropertyContact(request.CaretakerName ?? "", request.CaretakerPhone ?? "", request.CaretakerEmail);
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> RemoveAgentAsync(Guid id, Guid ownerId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Only the owner can remove an agent");
        listing.AgentId = null;
        listing.Agent = null;
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<ListingResponseDto?> RemoveCaretakerAsync(Guid id, Guid ownerId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return null;
        if (listing.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Only the owner can remove a caretaker");
        listing.CaretakerId = null;
        listing.Caretaker = null;
        listing.UpdatedAt = DateTime.UtcNow;
        await _listingRepository.UpdateAsync(listing);
        return await MapToResponseAsync(listing);
    }

    public async Task<bool> DeleteListingAsync(Guid id, Guid requesterId)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return false;
        if (listing.OwnerId != requesterId)
            throw new UnauthorizedAccessException("Only the owner can delete a listing");
        await _listingRepository.DeleteAsync(id);
        return true;
    }

    private static string? TrimOrNull(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private async Task<ListingResponseDto> MapToResponseAsync(Listing listing, Property? property = null)
    {
        property ??= await _propertyRepository.GetByIdAsync(listing.PropertyId);
        var terms = await _termsRepository.GetActiveByListingIdAsync(listing.Id);

        var names = await LoadClassificationNamesAsync(new[] { listing });
        return BuildResponseDto(listing, property, terms, names, _platformPaybill);
    }

    private async Task<PaginatedResult<ListingResponseDto>> CreatePaginatedResponseAsync(
        IEnumerable<Listing> listings, int totalCount, int page, int pageSize)
    {
        var list = listings.ToList();

        var propertyIds = list.Select(l => l.PropertyId).Distinct();
        var properties  = await _propertyRepository.GetByIdsAsync(propertyIds);

        var listingIds = list.Select(l => l.Id);
        var termsMap   = await _termsRepository.GetActiveByListingIdsAsync(listingIds);

        var names = await LoadClassificationNamesAsync(list);

        var items = list.Select(l => BuildResponseDto(
            l,
            properties.GetValueOrDefault(l.PropertyId),
            termsMap.GetValueOrDefault(l.Id),
            names,
            _platformPaybill
        )).ToList();

        var totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
        return new PaginatedResult<ListingResponseDto>(items, totalCount, page, pageSize, totalPages);
    }

    private static ListingResponseDto BuildResponseDto(
        Listing listing,
        Property? property,
        PropertyTerms? terms,
        ClassificationNames names,
        string platformPaybill)
    {
        var rules = property?.Rules.Select(r => new HouseRuleDto(r.Type, r.Description)).ToList()
                    ?? new List<HouseRuleDto>();

        return new ListingResponseDto(
            Id: listing.Id,
            ListingCode: listing.ListingCode,
            Title: listing.Title,
            Description: listing.Description,
            AvailabilityStatus: listing.AvailabilityStatus.ToString(),
            IsFeatured: listing.IsFeatured,
            RecommendedScore: listing.RecommendedScore,
            ListedDate: listing.ListedDate,
            Views: listing.Views,
            Rating: listing.Rating,
            RatingCount: listing.RatingCount,
            CreatedAt: listing.CreatedAt,
            UpdatedAt: listing.UpdatedAt,
            Property: new ListingPropertyInfo(
                Id: listing.PropertyId,
                PropertyCode: property?.PropertyCode ?? "",
                BuildingName: property?.BuildingName ?? "",
                YearBuilt: property?.YearBuilt,
                TotalFloors: property?.TotalFloors ?? 0,
                TotalUnits: property?.TotalUnits ?? 0
            ),
            Unit: new ListingUnitInfo(
                Number: listing.UnitNumber,
                Floor: listing.FloorNumber,
                PropertyType: listing.PropertyType.ToString(),
                ListingType: listing.ListingType.ToString(),
                Bedrooms: listing.Bedrooms,
                Bathrooms: listing.Bathrooms,
                SizeSqft: listing.SizeSqft,
                YearBuilt: listing.YearBuilt,
                IsFurnished: listing.IsFurnished,
                Developer: listing.Developer,
                Tenure: listing.Tenure?.ToString()
            ),
            Location: new LocationDto(
                listing.Location.Country,
                listing.Location.County,
                listing.Location.City,
                listing.Location.Suburb,
                listing.Location.Street,
                listing.Location.Latitude,
                listing.Location.Longitude
            ),
            Pricing: new ListingPricingDto(listing.Price, listing.PriceCurrency),
            Owner: new ListingOwnerDto(listing.OwnerId, listing.Owner.Name, listing.Owner.Phone, listing.Owner.Email),
            Agent: listing.Agent != null
                ? new ListingAgentDto(listing.AgentId ?? Guid.Empty, listing.Agent.Name, listing.Agent.Phone, listing.Agent.Email)
                : null,
            Caretaker: listing.CaretakerId.HasValue && listing.Caretaker != null
                ? new ListingCaretakerDto(listing.CaretakerId.Value, listing.Caretaker.Name, listing.Caretaker.Phone, listing.Caretaker.Email)
                : listing.CaretakerId.HasValue ? new ListingCaretakerDto(listing.CaretakerId.Value, "", "", null) : null,
            Images: new ListingImagesDto(
                Primary: listing.PrimaryImageUrl ?? listing.Images.FirstOrDefault(),
                Exterior: listing.StructuredImages.Exterior,
                LivingRoom: listing.StructuredImages.LivingRoom,
                Kitchen: listing.StructuredImages.Kitchen,
                DiningArea: listing.StructuredImages.DiningArea,
                Bedroom: listing.StructuredImages.Bedroom,
                Bathroom: listing.StructuredImages.Bathroom,
                Balcony: listing.StructuredImages.Balcony,
                Other: listing.StructuredImages.Other
            ),
            Amenities: listing.Amenities,
            Rules: rules,
            Terms: terms != null ? MapToTermsDto(terms) : null,
            Category: names.Category(listing.CategoryId),
            Subcategory: names.Subcategory(listing.SubcategoryId),
            FloorPlan: MapToFloorPlanDto(listing.FloorPlan),
            PaymentDetails: new ListingPaymentDetailsDto(
                PlatformPaybill: platformPaybill,
                AccountReference: listing.ListingCode
            ),
            UnitType: names.UnitType(listing.UnitTypeId)
        );
    }

    private sealed record ClassificationNames(
        IReadOnlyDictionary<Guid, string> Categories,
        IReadOnlyDictionary<Guid, string> Subcategories,
        IReadOnlyDictionary<Guid, string> UnitTypes)
    {
        private static ListingCategoryDto? Lookup(IReadOnlyDictionary<Guid, string> map, Guid? id) =>
            id.HasValue && map.TryGetValue(id.Value, out var name) ? new ListingCategoryDto(id.Value, name) : null;

        public ListingCategoryDto? Category(Guid? id) => Lookup(Categories, id);
        public ListingCategoryDto? Subcategory(Guid? id) => Lookup(Subcategories, id);
        public ListingCategoryDto? UnitType(Guid? id) => Lookup(UnitTypes, id);
    }

    private async Task<ClassificationNames> LoadClassificationNamesAsync(IReadOnlyCollection<Listing> listings)
    {
        var cats = await _categoryRepository.GetByIdsAsync(listings.Where(l => l.CategoryId.HasValue).Select(l => l.CategoryId!.Value));
        var subs = await _subcategoryRepository.GetByIdsAsync(listings.Where(l => l.SubcategoryId.HasValue).Select(l => l.SubcategoryId!.Value));
        var units = await _unitTypeRepository.GetByIdsAsync(listings.Where(l => l.UnitTypeId.HasValue).Select(l => l.UnitTypeId!.Value));
        return new ClassificationNames(
            cats.ToDictionary(kv => kv.Key, kv => kv.Value.Name),
            subs.ToDictionary(kv => kv.Key, kv => kv.Value.Name),
            units.ToDictionary(kv => kv.Key, kv => kv.Value.Name));
    }

    /// <summary>
    /// A classified property dictates its listings' category/subcategory - the listing only picks a unit
    /// type within it (required when the subcategory has any). Sending a different category/subcategory
    /// is rejected. An unclassified property leaves the full choice to the listing.
    /// </summary>
    private async Task<Classification> ResolveListingClassificationAsync(Guid? categoryId, Guid? subcategoryId, Guid? unitTypeId, Property property)
    {
        if (property.SubcategoryId.HasValue)
        {
            if ((subcategoryId.HasValue && subcategoryId != property.SubcategoryId) ||
                (categoryId.HasValue && categoryId != property.CategoryId))
                throw new ArgumentException("Listings inherit their property's category and subcategory; only the unit type can be chosen.");

            try
            {
                return await _classification.ResolveAsync(
                    new Classification(property.CategoryId, property.SubcategoryId, unitTypeId), requireUnitType: true);
            }
            catch (ArgumentException ex) when (ex.Message.StartsWith("Subcategory not found") || ex.Message.StartsWith("Category not found"))
            {
                // The property's own classification can point at a retired node - say where to fix it.
                throw new ArgumentException("This property's category/subcategory is no longer active - update the property's classification first.");
            }
        }

        var input = new Classification(categoryId, subcategoryId, unitTypeId);
        return input.IsEmpty ? input : await _classification.ResolveAsync(input, requireUnitType: true);
    }

    /// <summary>An explicitly sent PropertyType wins (legacy clients); otherwise it's derived from the taxonomy.</summary>
    private async Task<PropertyType> ResolvePropertyTypeAsync(string? requested, Classification classification, PropertyType fallback)
    {
        if (!string.IsNullOrWhiteSpace(requested) && Enum.TryParse<PropertyType>(requested, true, out var explicitType))
            return explicitType;

        var category = classification.CategoryId.HasValue ? await _categoryRepository.GetByIdAsync(classification.CategoryId.Value) : null;
        var subcategory = classification.SubcategoryId.HasValue ? await _subcategoryRepository.GetByIdAsync(classification.SubcategoryId.Value) : null;
        var unitType = classification.UnitTypeId.HasValue ? await _unitTypeRepository.GetByIdAsync(classification.UnitTypeId.Value) : null;
        return PropertyTypeMapper.FromSlugs(category?.Slug, subcategory?.Slug, unitType?.Slug) ?? fallback;
    }

    private static ListingTermsDto MapToTermsDto(PropertyTerms terms) => new(
        Id: terms.Id,
        MinLeasePeriod: terms.MinimumLeasePeriod,
        NoticePeriod: terms.NoticePeriod,
        Deposits: new ListingDepositsDto(
            Security: terms.SecurityDeposit,
            Water: terms.WaterDeposit,
            Electricity: terms.ElectricityDeposit,
            Token: terms.TokenDeposit,
            Garbage: terms.GarbageDeposit,
            Admin: terms.AdminFee,
            Currency: terms.Currency ?? "KES"
        ),
        PetPolicy: terms.PetPolicy,
        PaymentTerms: terms.PaymentTerms,
        PaymentMethods: new ListingPaymentMethodsDto(
            MpesaPaybill: terms.MpesaPaybill,
            MpesaTill: terms.MpesaTill,
            MpesaAccountNumber: terms.MpesaAccountNumber,
            BankName: terms.BankName,
            BankAccountName: terms.BankAccountName,
            BankAccountNumber: terms.BankAccountNumber,
            BankBranch: terms.BankBranch,
            Instructions: terms.PaymentInstructions
        ),
        HouseRules: terms.HouseRules,
        OnboardingInstructions: terms.OnboardingInstructions,
        AccessInstructions: terms.AccessInstructions,
        ItemsToCarry: terms.ItemsToCarry
    );

    private static ListingImages MapToListingImages(ListingImagesDto? dto)
    {
        if (dto == null) return ListingImages.Empty();
        return new ListingImages(
            Exterior: dto.Exterior ?? [],
            LivingRoom: dto.LivingRoom ?? [],
            Kitchen: dto.Kitchen ?? [],
            DiningArea: dto.DiningArea ?? [],
            Bedroom: dto.Bedroom ?? [],
            Bathroom: dto.Bathroom ?? [],
            Balcony: dto.Balcony ?? [],
            Other: dto.Other ?? []
        );
    }

    private static ListingFloorPlan? MapToFloorPlan(FloorPlanDto? dto)
    {
        if (dto == null) return null;
        return new ListingFloorPlan(
            Rooms: dto.Rooms.Select(r => new FloorPlanRoom(r.Id, r.Label, r.Points)).ToList(),
            Openings: dto.Openings.Select(o => new FloorPlanOpening(o.Id, o.From, o.To, o.Position, o.WidthMeters, o.Type)).ToList(),
            MetersPerPixel: dto.MetersPerPixel,
            SourceFileKey: dto.SourceFileKey,
            SourceFileType: dto.SourceFileType,
            DigitizedAt: dto.DigitizedAt,
            DigitizedByRole: dto.DigitizedByRole,
            AiProvider: dto.AiProvider,
            Hotspots: dto.Hotspots?.Select(h => new FloorPlanHotspot(h.Id, h.RoomId, h.Label, h.Order)).ToList() ?? [],
            AllowedCatalogIds: dto.AllowedCatalogIds ?? [],
            DefaultLayout: dto.DefaultLayout?.Select(i => new FloorPlanLayoutItem(i.CatalogId, i.RoomId, i.Position, i.RotationY)).ToList() ?? []
        );
    }

    private static FloorPlanDto? MapToFloorPlanDto(ListingFloorPlan? floorPlan)
    {
        if (floorPlan == null) return null;
        return new FloorPlanDto(
            Rooms: floorPlan.Rooms.Select(r => new FloorPlanRoomDto(r.Id, r.Label, r.Points)).ToList(),
            Openings: floorPlan.Openings.Select(o => new FloorPlanOpeningDto(o.Id, o.From, o.To, o.Position, o.WidthMeters, o.Type)).ToList(),
            MetersPerPixel: floorPlan.MetersPerPixel,
            SourceFileKey: floorPlan.SourceFileKey,
            SourceFileType: floorPlan.SourceFileType,
            DigitizedAt: floorPlan.DigitizedAt,
            DigitizedByRole: floorPlan.DigitizedByRole,
            AiProvider: floorPlan.AiProvider,
            Hotspots: (floorPlan.Hotspots ?? []).Select(h => new FloorPlanHotspotDto(h.Id, h.RoomId, h.Label, h.Order)).ToList(),
            AllowedCatalogIds: floorPlan.AllowedCatalogIds ?? [],
            DefaultLayout: (floorPlan.DefaultLayout ?? []).Select(i => new FloorPlanLayoutItemDto(i.CatalogId, i.RoomId, i.Position, i.RotationY)).ToList()
        );
    }

    private async Task TryComputeAndPersistEmbeddingAsync(Listing listing)
    {
        await TryComputeEmbeddingOnListingAsync(listing);
        if (listing.Embedding == null)
            return;
        try
        {
            await _listingRepository.UpdateAsync(listing);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to persist embedding for listing {ListingId}", listing.Id);
        }
    }

    private async Task TryComputeEmbeddingOnListingAsync(Listing listing)
    {
        try
        {
            var property = await _propertyRepository.GetByIdAsync(listing.PropertyId);
            var text = ListingEmbeddingTextBuilder.Build(listing, property?.BuildingName);
            listing.Embedding = await _embeddingService.EmbedAsync(text);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to compute embedding for listing {ListingId}", listing.Id);
        }
    }

    private static PropertyType ParsePropertyType(string value) =>
        Enum.TryParse<PropertyType>(value, true, out var result) ? result : PropertyType.Apartment;
    private static ListingType ParseListingType(string value) =>
        Enum.TryParse<ListingType>(value, true, out var result) ? result : ListingType.Rent;
    private static AvailabilityStatus ParseAvailabilityStatus(string value) =>
        Enum.TryParse<AvailabilityStatus>(value, true, out var result) ? result : AvailabilityStatus.Available;

    /// <summary>Lenient parse for search filtering - never throws, null on unrecognized/blank value.</summary>
    private static Tenure? ParseTenure(string? value) =>
        !string.IsNullOrWhiteSpace(value) && Enum.TryParse<Tenure>(value, true, out var result) ? result : null;

    /// <summary>Which Tenure values are valid for a given ListingType; null means Tenure doesn't apply
    /// (ShortStay/Lease) - any submitted value is ignored rather than rejected for those types.</summary>
    private static Tenure[]? AllowedTenuresFor(ListingType listingType) => listingType switch
    {
        ListingType.Sale => new[] { Tenure.CompleteTurnkey, Tenure.OffPlanUnderConstruction },
        ListingType.Rent => new[] { Tenure.LongTermLease, Tenure.ShortTermServicedVacation },
        _ => null
    };

    /// <summary>Resolves Tenure on listing creation. Sale/Rent listings must supply one of their
    /// allowed values (throws ArgumentException otherwise); any other ListingType silently ignores
    /// a submitted Tenure since it doesn't apply.</summary>
    private static Tenure? ResolveTenureForCreate(ListingType listingType, string? tenureValue)
    {
        var allowed = AllowedTenuresFor(listingType);
        if (allowed == null) return null;

        if (string.IsNullOrWhiteSpace(tenureValue) || !Enum.TryParse<Tenure>(tenureValue, true, out var tenure) || !allowed.Contains(tenure))
            throw new ArgumentException(
                $"Tenure is required for {listingType} listings and must be one of: {string.Join(", ", allowed)}.",
                nameof(tenureValue));

        return tenure;
    }

    /// <summary>Resolves an explicitly-submitted Tenure value on update against the listing's
    /// (possibly just-changed) ListingType. Only call this when the request actually supplies a
    /// Tenure - existing listings without one shouldn't be forced to add it on unrelated edits.</summary>
    private static Tenure? ResolveTenureForUpdate(ListingType listingType, string tenureValue)
    {
        var allowed = AllowedTenuresFor(listingType);
        if (allowed == null) return null;

        if (!Enum.TryParse<Tenure>(tenureValue, true, out var tenure) || !allowed.Contains(tenure))
            throw new ArgumentException(
                $"Tenure must be one of: {string.Join(", ", allowed)} for {listingType} listings.",
                nameof(tenureValue));

        return tenure;
    }
}
