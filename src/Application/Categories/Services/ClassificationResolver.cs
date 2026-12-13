using StayHere.Domain.Repositories;

namespace StayHere.Application.Categories.Services;

public record Classification(Guid? CategoryId, Guid? SubcategoryId, Guid? UnitTypeId)
{
    public bool IsEmpty => CategoryId == null && SubcategoryId == null && UnitTypeId == null;
}

/// <summary>
/// Validates a Category → Subcategory → UnitType selection and fills in missing parents (a
/// unit type implies its subcategory, which implies its category). Any mismatch, or a soft-deleted/
/// inactive node, throws ArgumentException (surfaced as 400 by the Functions).
/// </summary>
public class ClassificationResolver
{
    private readonly ICategoryRepository _categories;
    private readonly ISubcategoryRepository _subcategories;
    private readonly IUnitTypeRepository _unitTypes;

    public ClassificationResolver(ICategoryRepository categories, ISubcategoryRepository subcategories, IUnitTypeRepository unitTypes)
    {
        _categories = categories;
        _subcategories = subcategories;
        _unitTypes = unitTypes;
    }

    /// <param name="requireUnitType">When true and the chosen subcategory has active unit types, one must be picked.</param>
    public async Task<Classification> ResolveAsync(Classification input, bool requireUnitType)
    {
        if (input.IsEmpty) return input;

        var (categoryId, subcategoryId, unitTypeId) = (input.CategoryId, input.SubcategoryId, input.UnitTypeId);

        if (unitTypeId.HasValue)
        {
            var unitType = await _unitTypes.GetByIdAsync(unitTypeId.Value);
            if (unitType == null || unitType.DeletedAt != null || !unitType.IsActive)
                throw new ArgumentException("Unit type not found or inactive.");
            if (subcategoryId.HasValue && subcategoryId != unitType.SubcategoryId)
                throw new ArgumentException("Unit type does not belong to the selected subcategory.");
            subcategoryId = unitType.SubcategoryId;
        }

        if (subcategoryId.HasValue)
        {
            var subcategory = await _subcategories.GetByIdAsync(subcategoryId.Value);
            if (subcategory == null || subcategory.DeletedAt != null || !subcategory.IsActive)
                throw new ArgumentException("Subcategory not found or inactive.");
            if (categoryId.HasValue && categoryId != subcategory.CategoryId)
                throw new ArgumentException("Subcategory does not belong to the selected category.");
            categoryId = subcategory.CategoryId;

            if (requireUnitType && !unitTypeId.HasValue && await _unitTypes.SubcategoryHasActiveUnitTypesAsync(subcategoryId.Value))
                throw new ArgumentException($"A unit type is required for subcategory '{subcategory.Name}'.");
        }

        if (categoryId.HasValue)
        {
            var category = await _categories.GetByIdAsync(categoryId.Value);
            if (category == null || category.DeletedAt != null || !category.IsActive)
                throw new ArgumentException("Category not found or inactive.");
        }

        return new Classification(categoryId, subcategoryId, unitTypeId);
    }
}
