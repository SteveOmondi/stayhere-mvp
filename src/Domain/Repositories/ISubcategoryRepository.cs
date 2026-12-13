using StayHere.Domain.Entities;

namespace StayHere.Domain.Repositories;

public interface ISubcategoryRepository
{
    /// <summary>Returns the row even if soft-deleted (callers check DeletedAt) so legacy references still resolve a name.</summary>
    Task<Subcategory?> GetByIdAsync(Guid id);
    Task<IReadOnlyDictionary<Guid, Subcategory>> GetByIdsAsync(IEnumerable<Guid> ids);
    /// <summary>All non-deleted subcategories, active or not.</summary>
    Task<IEnumerable<Subcategory>> GetAllAsync();
    Task<IEnumerable<Subcategory>> GetActiveAsync();
    Task<IEnumerable<Subcategory>> GetByCategoryIdAsync(Guid categoryId);
    Task<IEnumerable<Subcategory>> GetByCityAsync(string city);
    Task<IEnumerable<Subcategory>> GetByCountryAsync(string country);
    Task CreateAsync(Subcategory subcategory);
    Task UpdateAsync(Subcategory subcategory);
    /// <summary>Soft-deletes the subcategory and cascades to its unit types.</summary>
    Task DeleteAsync(Guid id);
}
