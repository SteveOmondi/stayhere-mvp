namespace StayHere.Domain.Entities;

/// <summary>
/// Leaf of the classification, e.g. "Studios" under Residential Properties → Apartments.
/// Some subcategories have no unit types (e.g. Storage & Warehousing → Cold storage facilities);
/// a listing under such a subcategory simply has no UnitTypeId.
/// </summary>
public class UnitType
{
    public Guid Id { get; set; }
    public Guid SubcategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
