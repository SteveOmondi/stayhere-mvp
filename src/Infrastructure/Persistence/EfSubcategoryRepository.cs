using Microsoft.EntityFrameworkCore;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Infrastructure.Persistence;

public class EfSubcategoryRepository : ISubcategoryRepository
{
    private readonly StayHereDbContext _context;

    public EfSubcategoryRepository(StayHereDbContext context) => _context = context;

    private IQueryable<Subcategory> Live => _context.Subcategories.Where(s => s.DeletedAt == null);

    public async Task<Subcategory?> GetByIdAsync(Guid id) =>
        await _context.Subcategories.FindAsync(id);

    public async Task<IReadOnlyDictionary<Guid, Subcategory>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return new Dictionary<Guid, Subcategory>();
        return await _context.Subcategories.Where(s => idList.Contains(s.Id)).ToDictionaryAsync(s => s.Id);
    }

    public async Task<IEnumerable<Subcategory>> GetAllAsync() =>
        await Live
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Name)
            .ToListAsync();

    public async Task<IEnumerable<Subcategory>> GetActiveAsync() =>
        await Live
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Name)
            .ToListAsync();

    public async Task<IEnumerable<Subcategory>> GetByCategoryIdAsync(Guid categoryId) =>
        await Live
            .Where(s => s.CategoryId == categoryId && s.IsActive)
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Name)
            .ToListAsync();

    public async Task<IEnumerable<Subcategory>> GetByCityAsync(string city) =>
        await Live
            .Where(s => s.City.ToLower() == city.ToLower())
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Name)
            .ToListAsync();

    public async Task<IEnumerable<Subcategory>> GetByCountryAsync(string country) =>
        await Live
            .Where(s => s.Country.ToLower() == country.ToLower())
            .OrderBy(s => s.SortOrder).ThenBy(s => s.Name)
            .ToListAsync();

    public async Task CreateAsync(Subcategory subcategory)
    {
        _context.Subcategories.Add(subcategory);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subcategory subcategory)
    {
        _context.Subcategories.Update(subcategory);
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

            await _context.UnitTypes
                .Where(u => u.SubcategoryId == id && u.DeletedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.DeletedAt, now).SetProperty(u => u.IsActive, false).SetProperty(u => u.UpdatedAt, now));
            await _context.Subcategories
                .Where(s => s.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeletedAt, now).SetProperty(x => x.IsActive, false).SetProperty(x => x.UpdatedAt, now));

            await tx.CommitAsync();
        });
    }
}
