using StayHere.Domain.Entities;

namespace StayHere.Domain.Repositories;

/// <summary>
/// Repository for Property (building/complex) - not for individual listings.
/// </summary>
public interface IPropertyRepository
{
    Task<Property?> GetByIdAsync(Guid id);
    Task<IReadOnlyDictionary<Guid, Property>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<Property?> GetByPropertyCodeAsync(string propertyCode);
    Task<IEnumerable<Property>> GetAllAsync(int page = 1, int pageSize = 20);
    Task<IEnumerable<Property>> GetByOwnerIdAsync(Guid ownerId);
    Task<int> GetTotalCountAsync();
    Task CreateAsync(Property property);
    Task UpdateAsync(Property property);
    Task DeleteAsync(Guid id);

    [Obsolete("Race-prone (count-then-format with no lock) and superseded by the initials-based scheme. Kept only for any caller still using the old global P{nnnn} sequence.")]
    Task<string> GeneratePropertyCodeAsync();

    /// <summary>
    /// Assigns <see cref="Property.PropertyCode"/> (derived from <see cref="Property.BuildingName"/>
    /// via PropertyCodeGenerator.DeriveInitials, falling back to the legacy "P{nnnn}" sequence for
    /// degenerate names) and inserts the property atomically, retrying with a numeric suffix on a
    /// genuine unique-constraint collision. <paramref name="property"/> must not have
    /// PropertyCode set yet.
    /// </summary>
    Task<Property> CreateWithGeneratedCodeAsync(Property property);
}
