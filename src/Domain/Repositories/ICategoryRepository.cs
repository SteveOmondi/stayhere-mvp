using StayHere.Domain.Entities;

namespace StayHere.Domain.Repositories;

public interface ICategoryRepository
{
    /// <summary>Returns the row even if soft-deleted (callers check DeletedAt) so legacy references still resolve a name.</summary>
    Task<Category?> GetByIdAsync(Guid id);
    Task<IReadOnlyDictionary<Guid, Category>> GetByIdsAsync(IEnumerable<Guid> ids);
    /// <summary>All non-deleted categories, active or not.</summary>
    Task<IEnumerable<Category>> GetAllAsync();
    Task<IEnumerable<Category>> GetActiveAsync();
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    /// <summary>Soft-deletes the category and cascades to its subcategories and their unit types.</summary>
    Task DeleteAsync(Guid id);
}
