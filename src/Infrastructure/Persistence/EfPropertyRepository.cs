using Microsoft.EntityFrameworkCore;
using Npgsql;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;
using StayHere.Domain.Services;

namespace StayHere.Infrastructure.Persistence;

public class EfPropertyRepository : IPropertyRepository
{
    private readonly StayHereDbContext _context;

    public EfPropertyRepository(StayHereDbContext context)
    {
        _context = context;
    }

    public async Task<Property?> GetByIdAsync(Guid id)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
    }

    public async Task<IReadOnlyDictionary<Guid, Property>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return new Dictionary<Guid, Property>();
        return await _context.Properties
            .AsNoTracking()
            .Where(p => idList.Contains(p.Id) && p.DeletedAt == null)
            .ToDictionaryAsync(p => p.Id);
    }

    public async Task<Property?> GetByPropertyCodeAsync(string propertyCode)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.PropertyCode == propertyCode && p.DeletedAt == null);
    }

    public async Task<IEnumerable<Property>> GetAllAsync(int page = 1, int pageSize = 20)
    {
        return await _context.Properties
            .Where(p => p.DeletedAt == null)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetByOwnerIdAsync(Guid ownerId)
    {
        return await _context.Properties
            .Where(p => p.OwnerId == ownerId && p.DeletedAt == null)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Properties.CountAsync(p => p.DeletedAt == null);
    }

    public async Task CreateAsync(Property property)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Property property)
    {
        _context.Properties.Update(property);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property != null)
        {
            property.DeletedAt = DateTime.UtcNow;
            property.UpdatedAt = DateTime.UtcNow;
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<string> GeneratePropertyCodeAsync()
    {
        var count = await _context.Properties.CountAsync();
        return $"P{(count + 1001):D4}";
    }

    public async Task<Property> CreateWithGeneratedCodeAsync(Property property)
    {
        var baseCode = PropertyCodeGenerator.DeriveInitials(property.BuildingName) is { } initials
            ? initials
            : await GeneratePropertyCodeAsync();

        for (var attempt = 0; attempt < 50; attempt++)
        {
            property.PropertyCode = attempt == 0 ? baseCode : $"{baseCode}{attempt + 1}";
            _context.Properties.Add(property);
            try
            {
                await _context.SaveChangesAsync();
                return property;
            }
            catch (DbUpdateException ex) when (IsUniqueCodeViolation(ex))
            {
                _context.Entry(property).State = EntityState.Detached;
            }
        }

        throw new InvalidOperationException(
            $"Could not generate a unique PropertyCode for building '{property.BuildingName}' after 50 attempts (base code '{baseCode}').");
    }

    private static bool IsUniqueCodeViolation(DbUpdateException ex) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg
        && (pg.ConstraintName?.Contains("property_code", StringComparison.OrdinalIgnoreCase) ?? true);
}
