using StayHere.Application.Categories.Models;

namespace StayHere.Application.Common.Interfaces;

public interface IUnitTypeService
{
    Task<UnitTypeDto> CreateUnitTypeAsync(CreateUnitTypeRequest request);
    Task<UnitTypeDto?> GetUnitTypeByIdAsync(Guid id);
    Task<IEnumerable<UnitTypeDto>> GetAllUnitTypesAsync();
    Task<IEnumerable<UnitTypeDto>> GetActiveUnitTypesAsync();
    Task<IEnumerable<UnitTypeDto>> GetUnitTypesBySubcategoryIdAsync(Guid subcategoryId);
    Task<UnitTypeDto?> UpdateUnitTypeAsync(Guid id, UpdateUnitTypeRequest request);
    Task<bool> DeleteUnitTypeAsync(Guid id);

    /// <summary>Category → Subcategory → UnitType tree. activeOnly=false includes inactive (never soft-deleted) items, for admin screens.</summary>
    Task<IReadOnlyList<TaxonomyCategoryDto>> GetTaxonomyTreeAsync(bool activeOnly);
}
