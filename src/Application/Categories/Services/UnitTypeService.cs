using StayHere.Application.Categories.Models;
using StayHere.Application.Common.Interfaces;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Application.Categories.Services;

public class UnitTypeService : IUnitTypeService
{
    private readonly IUnitTypeRepository _unitTypeRepository;
    private readonly ISubcategoryRepository _subcategoryRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UnitTypeService(
        IUnitTypeRepository unitTypeRepository,
        ISubcategoryRepository subcategoryRepository,
        ICategoryRepository categoryRepository)
    {
        _unitTypeRepository = unitTypeRepository;
        _subcategoryRepository = subcategoryRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<UnitTypeDto> CreateUnitTypeAsync(CreateUnitTypeRequest request)
    {
        var subcategory = await GetLiveSubcategoryAsync(request.SubcategoryId);

        var unitType = new UnitType
        {
            Id = Guid.NewGuid(),
            SubcategoryId = request.SubcategoryId,
            Name = request.Name.Trim(),
            Slug = string.IsNullOrWhiteSpace(request.Slug) ? Slug.From(request.Name) : request.Slug.Trim(),
            Description = request.Description,
            IconUrl = request.IconUrl,
            IsActive = request.IsActive,
            SortOrder = request.SortOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitTypeRepository.CreateAsync(unitType);
        return MapToDto(unitType, subcategory.CategoryId);
    }

    public async Task<UnitTypeDto?> GetUnitTypeByIdAsync(Guid id)
    {
        var unitType = await _unitTypeRepository.GetByIdAsync(id);
        if (unitType == null || unitType.DeletedAt != null) return null;
        var subcategory = await _subcategoryRepository.GetByIdAsync(unitType.SubcategoryId);
        return MapToDto(unitType, subcategory?.CategoryId);
    }

    public async Task<IEnumerable<UnitTypeDto>> GetAllUnitTypesAsync() =>
        await MapManyAsync(await _unitTypeRepository.GetAllAsync());

    public async Task<IEnumerable<UnitTypeDto>> GetActiveUnitTypesAsync() =>
        await MapManyAsync(await _unitTypeRepository.GetActiveAsync());

    public async Task<IEnumerable<UnitTypeDto>> GetUnitTypesBySubcategoryIdAsync(Guid subcategoryId) =>
        await MapManyAsync(await _unitTypeRepository.GetActiveBySubcategoryIdAsync(subcategoryId));

    public async Task<UnitTypeDto?> UpdateUnitTypeAsync(Guid id, UpdateUnitTypeRequest request)
    {
        var unitType = await _unitTypeRepository.GetByIdAsync(id);
        if (unitType == null || unitType.DeletedAt != null) return null;

        if (request.SubcategoryId.HasValue && request.SubcategoryId != unitType.SubcategoryId)
        {
            await GetLiveSubcategoryAsync(request.SubcategoryId.Value);
            unitType.SubcategoryId = request.SubcategoryId.Value;
        }
        if (!string.IsNullOrWhiteSpace(request.Name)) unitType.Name = request.Name.Trim();
        if (!string.IsNullOrWhiteSpace(request.Slug)) unitType.Slug = request.Slug.Trim();
        if (request.Description != null) unitType.Description = request.Description;
        if (request.IconUrl != null) unitType.IconUrl = request.IconUrl;
        if (request.IsActive.HasValue) unitType.IsActive = request.IsActive.Value;
        if (request.SortOrder.HasValue) unitType.SortOrder = request.SortOrder.Value;
        unitType.UpdatedAt = DateTime.UtcNow;

        await _unitTypeRepository.UpdateAsync(unitType);
        var subcategory = await _subcategoryRepository.GetByIdAsync(unitType.SubcategoryId);
        return MapToDto(unitType, subcategory?.CategoryId);
    }

    public async Task<bool> DeleteUnitTypeAsync(Guid id)
    {
        var unitType = await _unitTypeRepository.GetByIdAsync(id);
        if (unitType == null || unitType.DeletedAt != null) return false;

        await _unitTypeRepository.DeleteAsync(id);
        return true;
    }

    public async Task<IReadOnlyList<TaxonomyCategoryDto>> GetTaxonomyTreeAsync(bool activeOnly)
    {
        var categories = activeOnly ? await _categoryRepository.GetActiveAsync() : await _categoryRepository.GetAllAsync();
        var subcategories = activeOnly ? await _subcategoryRepository.GetActiveAsync() : await _subcategoryRepository.GetAllAsync();
        var unitTypes = activeOnly ? await _unitTypeRepository.GetActiveAsync() : await _unitTypeRepository.GetAllAsync();

        var unitTypesBySub = unitTypes.ToLookup(u => u.SubcategoryId);
        var subsByCategory = subcategories.Where(s => s.CategoryId.HasValue).ToLookup(s => s.CategoryId!.Value);

        return categories.Select(c => new TaxonomyCategoryDto(
            c.Id, c.Name, c.Slug, c.Description, c.IconUrl, c.IsActive, c.SortOrder,
            subsByCategory[c.Id].Select(s => new TaxonomySubcategoryDto(
                s.Id, s.Name, s.Slug, s.Description, s.IconUrl, s.IsActive, s.SortOrder,
                unitTypesBySub[s.Id]
                    .Select(u => new TaxonomyUnitTypeDto(u.Id, u.Name, u.Slug, u.Description, u.IconUrl, u.IsActive, u.SortOrder))
                    .ToList()
            )).ToList()
        )).ToList();
    }

    private async Task<Subcategory> GetLiveSubcategoryAsync(Guid subcategoryId)
    {
        var subcategory = await _subcategoryRepository.GetByIdAsync(subcategoryId);
        if (subcategory == null || subcategory.DeletedAt != null)
            throw new ArgumentException("Subcategory not found.");
        return subcategory;
    }

    private async Task<IEnumerable<UnitTypeDto>> MapManyAsync(IEnumerable<UnitType> unitTypes)
    {
        var list = unitTypes.ToList();
        var subs = await _subcategoryRepository.GetByIdsAsync(list.Select(u => u.SubcategoryId));
        return list.Select(u => MapToDto(u, subs.GetValueOrDefault(u.SubcategoryId)?.CategoryId));
    }

    private static UnitTypeDto MapToDto(UnitType u, Guid? categoryId) =>
        new(u.Id, u.SubcategoryId, categoryId, u.Name, u.Slug, u.Description, u.IconUrl, u.IsActive, u.SortOrder, u.CreatedAt, u.UpdatedAt);
}
