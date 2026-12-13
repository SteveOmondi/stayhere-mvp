namespace StayHere.Application.Categories.Models;

// ── Parent Category ──────────────────────────────────────────────────────────

public record CreateCategoryRequest(
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool IsActive = true,
    int SortOrder = 0
);

public record UpdateCategoryRequest(
    string? Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool? IsActive,
    int? SortOrder
);

public record CategoryDto(
    Guid Id,
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool IsActive,
    int SortOrder,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// ── Subcategory ──────────────────────────────────────────────────────────────

public record CreateSubcategoryRequest(
    Guid? CategoryId,
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    /// <summary>Optional geo-scoping; blank = available everywhere.</summary>
    string? Country = null,
    string? City = null,
    bool IsActive = true,
    int SortOrder = 0
);

public record UpdateSubcategoryRequest(
    Guid? CategoryId,
    string? Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    string? Country,
    string? City,
    bool? IsActive,
    int? SortOrder
);

public record SubcategoryDto(
    Guid Id,
    Guid? CategoryId,
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    string Country,
    string City,
    bool IsActive,
    int SortOrder,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// ── Unit Type ────────────────────────────────────────────────────────────────

public record CreateUnitTypeRequest(
    Guid SubcategoryId,
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool IsActive = true,
    int SortOrder = 0
);

public record UpdateUnitTypeRequest(
    Guid? SubcategoryId,
    string? Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool? IsActive,
    int? SortOrder
);

public record UnitTypeDto(
    Guid Id,
    Guid SubcategoryId,
    Guid? CategoryId,
    string Name,
    string? Slug,
    string? Description,
    string? IconUrl,
    bool IsActive,
    int SortOrder,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// ── Full tree (for cascading pickers) ────────────────────────────────────────

public record TaxonomyUnitTypeDto(Guid Id, string Name, string? Slug, string? Description, string? IconUrl, bool IsActive, int SortOrder);

public record TaxonomySubcategoryDto(
    Guid Id, string Name, string? Slug, string? Description, string? IconUrl, bool IsActive, int SortOrder,
    IReadOnlyList<TaxonomyUnitTypeDto> UnitTypes);

public record TaxonomyCategoryDto(
    Guid Id, string Name, string? Slug, string? Description, string? IconUrl, bool IsActive, int SortOrder,
    IReadOnlyList<TaxonomySubcategoryDto> Subcategories);
