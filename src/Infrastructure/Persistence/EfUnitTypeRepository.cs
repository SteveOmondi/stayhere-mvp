using Microsoft.EntityFrameworkCore;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Infrastructure.Persistence;

public class EfUnitTypeRepository : IUnitTypeRepository
{
    private readonly StayHereDbContext _context;

    public EfUnitTypeRepository(StayHereDbContext context) => _context = context;

    private IQueryable<UnitType> Live => _context.UnitTypes.Where(u => u.DeletedAt == null);

    public async Task<UnitType?> GetByIdAsync(Guid id) =>
        await _context.UnitTypes.FindAsync(id);

    public async Task<IReadOnlyDictionary<Guid, UnitType>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return new Dictionary<Guid, UnitType>();
        return await _context.UnitTypes.Where(u => idList.Contains(u.Id)).ToDictionaryAsync(u => u.Id);
    }

    public async Task<IEnumerable<UnitType>> GetAllAsync() =>
        await Live
            .OrderBy(u => u.SortOrder).ThenBy(u => u.Name)
            .ToListAsync();

    public async Task<IEnumerable<UnitType>> GetActiveAsync() =>
        await Live
            .Where(u => u.IsActive)
            .OrderBy(u => u.SortOrder).ThenBy(u => u.Name)
            .ToListAsync();

    public async Task<IEnumerable<UnitType>> GetActiveBySubcategoryIdAsync(Guid subcategoryId) =>
        await Live
            .Where(u => u.SubcategoryId == subcategoryId && u.IsActive)
            .OrderBy(u => u.SortOrder).ThenBy(u => u.Name)
            .ToListAsync();

    public Task<bool> SubcategoryHasActiveUnitTypesAsync(Guid subcategoryId) =>
        Live.AnyAsync(u => u.SubcategoryId == subcategoryId && u.IsActive);

    public async Task CreateAsync(UnitType unitType)
    {
        _context.UnitTypes.Add(unitType);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UnitType unitType)
    {
        _context.UnitTypes.Update(unitType);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;
        await _context.UnitTypes
            .Where(u => u.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.DeletedAt, now).SetProperty(u => u.IsActive, false).SetProperty(u => u.UpdatedAt, now));
    }
}
