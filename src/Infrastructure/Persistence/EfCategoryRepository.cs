using Microsoft.EntityFrameworkCore;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Infrastructure.Persistence;

public class EfCategoryRepository : ICategoryRepository
{
    private readonly StayHereDbContext _context;

    public EfCategoryRepository(StayHereDbContext context) => _context = context;

    public async Task<Category?> GetByIdAsync(Guid id) =>
        await _context.Categories.FindAsync(id);

    public async Task<IReadOnlyDictionary<Guid, Category>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return new Dictionary<Guid, Category>();
        return await _context.Categories.Where(c => idList.Contains(c.Id)).ToDictionaryAsync(c => c.Id);
    }

    public async Task<IEnumerable<Category>> GetAllAsync() =>
        await _context.Categories
            .Where(c => c.DeletedAt == null)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync();

    public async Task<IEnumerable<Category>> GetActiveAsync() =>
        await _context.Categories
            .Where(c => c.IsActive && c.DeletedAt == null)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync();

    public async Task CreateAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;
        // Retry-on-failure is enabled, so a manual transaction must run inside the execution strategy.
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _context.Database.BeginTransactionAsync();

            var subIds = _context.Subcategories.Where(s => s.CategoryId == id && s.DeletedAt == null).Select(s => s.Id);
            await _context.UnitTypes
                .Where(u => subIds.Contains(u.SubcategoryId) && u.DeletedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.DeletedAt, now).SetProperty(u => u.IsActive, false).SetProperty(u => u.UpdatedAt, now));
            await _context.Subcategories
                .Where(s => s.CategoryId == id && s.DeletedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeletedAt, now).SetProperty(x => x.IsActive, false).SetProperty(x => x.UpdatedAt, now));
            await _context.Categories
                .Where(c => c.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.DeletedAt, now).SetProperty(c => c.IsActive, false).SetProperty(c => c.UpdatedAt, now));

            await tx.CommitAsync();
        });
    }
}
