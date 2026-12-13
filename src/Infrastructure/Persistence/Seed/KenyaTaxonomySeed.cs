using StayHere.Application.Categories;
using StayHere.Domain.Entities;

namespace StayHere.Infrastructure.Persistence.Seed;

/// <summary>
/// Kenya-focused Category → Subcategory → UnitType taxonomy (12 / 114 / 95). IDs are deterministic
/// (category c2..-0000000000CC, subcategory d2..-00000000CCSS, unit type e2..-0000CCSSUU, all
/// decimal positions) so migrations and data fixes can reference them. Flat categories (Storage,
/// Industrial, Hospitality, ...) have subcategories with no unit types by design.
/// Changing anything here changes HasData, so do it through a new migration.
/// </summary>
public static class KenyaTaxonomySeed
{
    public static readonly DateTime SeedTimestamp = new(2026, 12, 13, 0, 0, 0, DateTimeKind.Utc);

    private record Sub(string Name, params string[] UnitTypes);
    private record Cat(string Name, string Description, params Sub[] Subs);

    private static Sub Flat(string name) => new(name);

    private static readonly Cat[] Tree =
    {
        new("Residential Properties", "Houses, apartments, rooms and short-stay homes",
            new Sub("Apartments", "Bedsitters", "Studios", "1-bedroom apartments", "2-bedroom apartments", "3-bedroom apartments", "4+ bedroom apartments", "Penthouses", "Duplex apartments"),
            new Sub("Houses", "Bungalows", "Maisonettes", "Townhouses", "Villas", "Mansions", "Detached houses", "Semi-detached houses", "Duplex houses"),
            new Sub("Rooms & Shared Accommodation", "Single rooms", "Bedsitters", "Shared rooms", "Hostels", "Student accommodation", "Staff quarters / DSQs"),
            new Sub("Short-Stay Residential", "Furnished apartments", "Airbnb homes", "Holiday homes", "Serviced apartments", "Guest houses")),

        new("Land & Plots", "Residential, commercial, agricultural and industrial land",
            new Sub("Residential plots", "50 × 100 plots", "40 × 80 plots", "1/8 acre plots", "1/4 acre plots", "1/2 acre plots", "1 acre plots"),
            new Sub("Commercial land", "Retail development plots", "Office development plots", "Shopping centre plots", "Mixed-use plots"),
            new Sub("Agricultural land", "Farmland", "Ranches", "Dairy farming land", "Livestock grazing land", "Horticultural farms", "Greenhouse farming land", "Tea and coffee farms"),
            new Sub("Industrial land", "Factory plots", "Warehouse plots", "Industrial plots"),
            Flat("Beachfront and recreational land"),
            Flat("Undeveloped / raw land")),

        new("Commercial Properties & Business Spaces", "Shops, offices and business premises",
            new Sub("Shops and Retail", "Retail shops", "Street-front shops", "Shopping stalls", "Kiosks", "Showrooms", "Supermarket spaces", "Shopping complexes", "Shopping malls", "Plazas"),
            new Sub("Office Spaces", "Private offices", "Shared offices", "Co-working spaces", "Serviced offices", "Executive offices", "Entire office floors", "Business centres", "Meeting rooms"),
            new Sub("Business Premises", "Restaurants", "Cafes", "Bars and lounges", "Butcheries", "Bakeries", "Salons and barbershops", "Spas", "Laundries", "Commercial kitchens", "Petrol stations")),

        new("Storage & Warehousing", "Warehouses, go-downs and storage facilities",
            Flat("Warehouses / Go-downs"), Flat("General storage units"), Flat("Self-storage units"), Flat("Cold storage facilities"),
            Flat("Freezer storage facilities"), Flat("Refrigerated warehouses"), Flat("Grain storage facilities"), Flat("Document and archive storage"),
            Flat("Container storage yards"), Flat("Building material storage yards"), Flat("Agricultural produce storage"), Flat("Distribution centres")),

        new("Industrial Properties", "Factories, plants and workshops",
            Flat("Factories"), Flat("Manufacturing plants"), Flat("Processing plants"), Flat("Industrial workshops"),
            Flat("Mechanical workshops"), Flat("Welding and fabrication workshops"), Flat("Carpentry workshops"), Flat("Industrial sheds"),
            Flat("Industrial parks"), Flat("Production facilities"), Flat("Assembly plants"), Flat("Industrial yards")),

        new("Hospitality & Accommodation", "Hotels, lodges, resorts and short stays",
            Flat("Hotels"), Flat("Motels"), Flat("Guest houses"), Flat("Lodges"),
            Flat("Safari lodges"), Flat("Resorts"), Flat("Beach resorts"), Flat("Holiday cottages"),
            Flat("Bed and breakfasts"), Flat("Backpacker hostels"), Flat("Serviced accommodation"), Flat("Camping and glamping facilities")),

        new("Event & Function Spaces", "Halls, gardens and conference venues",
            Flat("Wedding venues"), Flat("Wedding gardens"), Flat("Conference halls"), Flat("Function halls"),
            Flat("Banquet halls"), Flat("Community halls"), Flat("Meeting rooms"), Flat("Training halls"),
            Flat("Party venues"), Flat("Outdoor event grounds"), Flat("Rooftop event spaces"), Flat("Exhibition spaces"),
            Flat("Concert and entertainment venues")),

        new("Agricultural Properties & Farms", "Established, operational farms - agricultural land for sale belongs under Land & Plots",
            Flat("Dairy farms"), Flat("Poultry farms"), Flat("Livestock farms"), Flat("Ranches"),
            Flat("Crop farms"), Flat("Horticultural farms"), Flat("Greenhouses"), Flat("Fish farms"),
            Flat("Irrigated farms"), Flat("Orchards"), Flat("Farmhouses"), Flat("Agricultural sheds"),
            Flat("Farm storage facilities")),

        new("Parking & Vehicle Facilities", "Parking, garages and vehicle yards",
            Flat("Residential parking bays"), Flat("Commercial parking bays"), Flat("Basement parking"), Flat("Open-air parking"),
            Flat("Covered parking"), Flat("Garages"), Flat("Truck parking yards"), Flat("Bus parking yards"),
            Flat("Container truck yards"), Flat("Vehicle storage facilities"), Flat("Car wash premises"), Flat("Vehicle service centres")),

        new("Educational & Institutional Properties", "Schools, colleges and training facilities",
            Flat("Nursery schools"), Flat("Daycare centres"), Flat("Primary schools"), Flat("Secondary schools"),
            Flat("International schools"), Flat("Colleges"), Flat("Universities"), Flat("Technical training centres"),
            Flat("Vocational institutions"), Flat("Student hostels"), Flat("Tuition centres"), Flat("Training facilities")),

        new("Healthcare Properties", "Hospitals, clinics and medical facilities",
            Flat("Hospitals"), Flat("Medical centres"), Flat("Clinics"), Flat("Dental clinics"),
            Flat("Maternity facilities"), Flat("Diagnostic centres"), Flat("Medical laboratories"), Flat("Pharmacies"),
            Flat("Rehabilitation centres"), Flat("Nursing homes"), Flat("Medical office suites")),

        new("Special-Purpose & Recreational Properties", "Sports, religious, recreational and other special-purpose properties",
            new Sub("Sports facilities", "Football pitches", "Basketball courts", "Tennis courts", "Swimming pools", "Gyms", "Sports complexes"),
            new Sub("Religious properties", "Churches", "Church halls", "Mosques", "Religious centres"),
            new Sub("Recreational facilities", "Children's play centres", "Amusement parks", "Recreation grounds", "Picnic sites"),
            new Sub("Other special-purpose properties", "Data centres", "Telecom tower sites", "Petrol and fuel depots", "Solar farms", "Cemeteries", "Funeral homes", "Recycling facilities")),
    };

    public static Guid CategoryId(int c) => Guid.Parse($"c2000000-0000-0000-0000-{c:D12}");
    public static Guid SubcategoryId(int c, int s) => Guid.Parse($"d2000000-0000-0000-0000-{c * 100 + s:D12}");
    public static Guid UnitTypeId(int c, int s, int u) => Guid.Parse($"e2000000-0000-0000-0000-{c * 10000 + s * 100 + u:D12}");

    public static (List<Category> Categories, List<Subcategory> Subcategories, List<UnitType> UnitTypes) Build()
    {
        var categories = new List<Category>();
        var subcategories = new List<Subcategory>();
        var unitTypes = new List<UnitType>();

        for (var ci = 0; ci < Tree.Length; ci++)
        {
            var cat = Tree[ci];
            var c = ci + 1;
            categories.Add(new Category
            {
                Id = CategoryId(c), Name = cat.Name, Slug = Slug.From(cat.Name), Description = cat.Description,
                IsActive = true, SortOrder = c, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            });

            for (var si = 0; si < cat.Subs.Length; si++)
            {
                var sub = cat.Subs[si];
                var s = si + 1;
                subcategories.Add(new Subcategory
                {
                    Id = SubcategoryId(c, s), CategoryId = CategoryId(c), Name = sub.Name, Slug = Slug.From(sub.Name),
                    Country = string.Empty, City = string.Empty,
                    IsActive = true, SortOrder = s, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
                });

                for (var ui = 0; ui < sub.UnitTypes.Length; ui++)
                {
                    var u = ui + 1;
                    unitTypes.Add(new UnitType
                    {
                        Id = UnitTypeId(c, s, u), SubcategoryId = SubcategoryId(c, s), Name = sub.UnitTypes[ui], Slug = Slug.From(sub.UnitTypes[ui]),
                        IsActive = true, SortOrder = u, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
                    });
                }
            }
        }

        return (categories, subcategories, unitTypes);
    }
}
