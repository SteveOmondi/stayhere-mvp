namespace StayHere.Domain.Entities;

/// <summary>Top level of the Category → Subcategory → UnitType classification, e.g. "Residential Properties".</summary>
public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    /// <summary>Soft-delete marker - deleted rows are hidden everywhere (unlike IsActive=false, which only hides them from public pickers).</summary>
    public DateTime? DeletedAt { get; set; }
}
