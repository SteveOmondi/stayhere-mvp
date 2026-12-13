using StayHere.Domain.Entities;

namespace StayHere.Application.Categories;

/// <summary>
/// Derives the legacy <see cref="PropertyType"/> (still used by search filters and the AI agent)
/// from a listing's taxonomy, so clients no longer have to send it. Keyed on seed slugs.
/// </summary>
public static class PropertyTypeMapper
{
    public static PropertyType? FromSlugs(string? categorySlug, string? subcategorySlug, string? unitTypeSlug)
    {
        var unit = unitTypeSlug ?? string.Empty;
        if (unit.Contains("studio")) return PropertyType.Studio;
        if (unit.Contains("bedsitter")) return PropertyType.Bedsitter;
        if (unit.Contains("penthouse")) return PropertyType.Penthouse;
        if (unit.Contains("villa")) return PropertyType.Villa;
        if (unit.Contains("townhouse")) return PropertyType.Townhouse;
        if (unit.Contains("co-working") || unit.Contains("shared-offices")) return PropertyType.Workspace;
        if (unit.Contains("stall") || unit.Contains("kiosk")) return PropertyType.Stall;

        switch (subcategorySlug)
        {
            case "apartments":
            case "short-stay-residential":
                return PropertyType.Apartment;
            case "houses":
                return PropertyType.House;
            case "rooms-and-shared-accommodation":
                return PropertyType.Bedsitter;
            case "office-spaces":
                return PropertyType.Office;
            case "shops-and-retail":
                return PropertyType.Shop;
        }

        return categorySlug switch
        {
            null or "" => null,
            "residential-properties" => PropertyType.Apartment,
            "land-and-plots" or "agricultural-properties-and-farms" => PropertyType.Land,
            "storage-and-warehousing" => PropertyType.Warehouse,
            _ => PropertyType.Commercial
        };
    }
}
