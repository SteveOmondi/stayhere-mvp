using StayHere.Domain.Entities;

namespace StayHere.Domain.Repositories;

public interface IUnitTypeRepository
{
    /// <summary>Returns the row even if soft-deleted (callers check DeletedAt) so legacy references still resolve a name.</summary>
    Task<UnitType?> GetByIdAsync(Guid id);
    Task<IReadOnlyDictionary<Guid, UnitType>> GetByIdsAsync(IEnumerable<Guid> ids);
    /// <summary>All non-deleted unit types, active or not.</summary>
    Task<IEnumerable<UnitType>> GetAllAsync();
    Task<IEnumerable<UnitType>> GetActiveAsync();
    Task<IEnumerable<UnitType>> GetActiveBySubcategoryIdAsync(Guid subcategoryId);
    Task<bool> SubcategoryHasActiveUnitTypesAsync(Guid subcategoryId);
    Task CreateAsync(UnitType unitType);
    Task UpdateAsync(UnitType unitType);
    Task DeleteAsync(Guid id);
}
