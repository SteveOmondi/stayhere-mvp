using StayHere.Application.Categories.Models;
using StayHere.Application.Common.Interfaces;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Application.Categories.Services;

public class SubcategoryService : ISubcategoryService
{
    private readonly ISubcategoryRepository _subcategoryRepository;
    private readonly ICategoryRepository _categoryRepository;

    public SubcategoryService(ISubcategoryRepository subcategoryRepository, ICategoryRepository categoryRepository)
    {
        _subcategoryRepository = subcategoryRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<SubcategoryDto> CreateSubcategoryAsync(CreateSubcategoryRequest request)
    {
        if (!request.CategoryId.HasValue)
            throw new ArgumentException("CategoryId is required.");
        await EnsureCategoryExistsAsync(request.CategoryId.Value);

        var subcategory = new Subcategory
        {
            Id = Guid.NewGuid(),
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Slug = string.IsNullOrWhiteSpace(request.Slug) ? Slug.From(request.Name) : request.Slug.Trim(),
            Description = request.Description,
            IconUrl = request.IconUrl,
            Country = request.Country?.Trim() ?? string.Empty,
            City = request.City?.Trim() ?? string.Empty,
            IsActive = request.IsActive,
            SortOrder = request.SortOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _subcategoryRepository.CreateAsync(subcategory);
        return MapToDto(subcategory);
    }

    public async Task<SubcategoryDto?> GetSubcategoryByIdAsync(Guid id)
    {
        var subcategory = await _subcategoryRepository.GetByIdAsync(id);
        return subcategory == null || subcategory.DeletedAt != null ? null : MapToDto(subcategory);
    }

    public async Task<IEnumerable<SubcategoryDto>> GetAllSubcategoriesAsync()
    {
        var subcategories = await _subcategoryRepository.GetAllAsync();
        return subcategories.Select(MapToDto);
    }

    public async Task<IEnumerable<SubcategoryDto>> GetActiveSubcategoriesAsync()
    {
        var subcategories = await _subcategoryRepository.GetActiveAsync();
        return subcategories.Select(MapToDto);
    }

    public async Task<IEnumerable<SubcategoryDto>> GetSubcategoriesByCategoryIdAsync(Guid categoryId)
    {
        var subcategories = await _subcategoryRepository.GetByCategoryIdAsync(categoryId);
        return subcategories.Select(MapToDto);
    }

    public async Task<IEnumerable<SubcategoryDto>> GetSubcategoriesByCityAsync(string city)
    {
        var subcategories = await _subcategoryRepository.GetByCityAsync(city);
        return subcategories.Select(MapToDto);
    }

    public async Task<IEnumerable<SubcategoryDto>> GetSubcategoriesByCountryAsync(string country)
    {
        var subcategories = await _subcategoryRepository.GetByCountryAsync(country);
        return subcategories.Select(MapToDto);
    }

    public async Task<SubcategoryDto?> UpdateSubcategoryAsync(Guid id, UpdateSubcategoryRequest request)
    {
        var subcategory = await _subcategoryRepository.GetByIdAsync(id);
        if (subcategory == null || subcategory.DeletedAt != null) return null;

        if (request.CategoryId.HasValue && request.CategoryId != subcategory.CategoryId)
        {
            await EnsureCategoryExistsAsync(request.CategoryId.Value);
            subcategory.CategoryId = request.CategoryId.Value;
        }
        if (!string.IsNullOrWhiteSpace(request.Name)) subcategory.Name = request.Name.Trim();
        if (!string.IsNullOrWhiteSpace(request.Slug)) subcategory.Slug = request.Slug.Trim();
        if (request.Description != null) subcategory.Description = request.Description;
        if (request.IconUrl != null) subcategory.IconUrl = request.IconUrl;
        if (request.Country != null) subcategory.Country = request.Country.Trim();
        if (request.City != null) subcategory.City = request.City.Trim();
        if (request.IsActive.HasValue) subcategory.IsActive = request.IsActive.Value;
        if (request.SortOrder.HasValue) subcategory.SortOrder = request.SortOrder.Value;
        subcategory.UpdatedAt = DateTime.UtcNow;

        await _subcategoryRepository.UpdateAsync(subcategory);
        return MapToDto(subcategory);
    }

    public async Task<bool> DeleteSubcategoryAsync(Guid id)
    {
        var subcategory = await _subcategoryRepository.GetByIdAsync(id);
        if (subcategory == null || subcategory.DeletedAt != null) return false;

        await _subcategoryRepository.DeleteAsync(id);
        return true;
    }

    private async Task EnsureCategoryExistsAsync(Guid categoryId)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId);
        if (category == null || category.DeletedAt != null)
            throw new ArgumentException("Category not found.");
    }

    private static SubcategoryDto MapToDto(Subcategory s) =>
        new(s.Id, s.CategoryId, s.Name, s.Slug, s.Description, s.IconUrl, s.Country, s.City, s.IsActive, s.SortOrder, s.CreatedAt, s.UpdatedAt);
}
