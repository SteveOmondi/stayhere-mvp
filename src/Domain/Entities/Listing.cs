namespace StayHere.Domain.Entities;

/// <summary>
/// A specific listable unit within a Property e.g. "2 Bedroom Apartment" in Fairdeal Apartments, Unit 5A, Floor 2.
/// </summary>
public class Listing
{
    public Guid Id { get; set; }
    public string ListingCode { get; set; } = string.Empty;
    public Guid PropertyId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public int FloorNumber { get; set; }
    /// <summary>Specific title e.g. "2 Bedroom Apartment"</summary>
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public string PriceCurrency { get; set; } = "KES";
    public PropertyType PropertyType { get; set; }
    public ListingType ListingType { get; set; }
    /// <summary>Only meaningful when ListingType is Sale or Rent; null for ShortStay/Lease.</summary>
    public Tenure? Tenure { get; set; }

    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public bool IsFurnished { get; set; }

    public PropertyLocation Location { get; set; } = null!;

    public List<string> Amenities { get; set; } = new();
    public string? PrimaryImageUrl { get; set; }
    /// <summary>Legacy flat image list (kept for backward compat). New code uses StructuredImages.</summary>
    public List<string> Images { get; set; } = new();
    /// <summary>Sectioned images: Exterior, LivingRoom, Kitchen, DiningArea, Bedroom, Bathroom, Balcony, Other.</summary>
    public ListingImages StructuredImages { get; set; } = ListingImages.Empty();
    /// <summary>Optional digitized floor plan (rooms, doors/windows, scale). Null if none uploaded.</summary>
    public ListingFloorPlan? FloorPlan { get; set; }

    public int? SizeSqft { get; set; }
    public int? YearBuilt { get; set; }
    public string? Developer { get; set; }

    public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.Available;

    public PropertyContact Owner { get; set; } = null!;
    public PropertyContact? Agent { get; set; }
    public PropertyContact? Caretaker { get; set; }

    public Guid? CategoryId { get; set; }
    public Guid? SubcategoryId { get; set; }
    public Guid? UnitTypeId { get; set; }

    public Guid OwnerId { get; set; }
    public Guid? AgentId { get; set; }
    public Guid? CaretakerId { get; set; }

    public DateTime ListedDate { get; set; }
    public int Views { get; set; }
    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public bool IsFeatured { get; set; }
    public decimal RecommendedScore { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    /// <summary>Semantic embedding for pgvector similarity search (768 dimensions, text-embedding-004).</summary>
    public float[]? Embedding { get; set; }
}
