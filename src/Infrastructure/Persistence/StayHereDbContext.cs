using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pgvector;
using StayHere.Domain;
using StayHere.Domain.Entities;
using StayHere.Infrastructure.Persistence.Seed;
using System.Text.Json;

namespace StayHere.Infrastructure.Persistence;

public class StayHereDbContext : DbContext
{
    public StayHereDbContext(DbContextOptions<StayHereDbContext> options) : base(options)
    {
    }

    private static readonly ValueConverter<string?, string?> NullablePhoneConverter = new(
        v => v == null ? null : v.Replace("+", ""), 
        v => v
    );

    private static readonly ValueConverter<string, string> PhoneConverter = new(
        v => (v ?? string.Empty).Replace("+", ""), 
        v => v ?? string.Empty
    );

    public DbSet<User> Users => Set<User>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<PropertyOwner> PropertyOwners => Set<PropertyOwner>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Caretaker> Caretakers => Set<Caretaker>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerProperty> CustomerProperties => Set<CustomerProperty>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<OtpVerification> OtpVerifications => Set<OtpVerification>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Subcategory> Subcategories => Set<Subcategory>();
    public DbSet<UnitType> UnitTypes => Set<UnitType>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<RoleDefinition> RoleDefinitions => Set<RoleDefinition>();
    public DbSet<UserTypeDefinition> UserTypeDefinitions => Set<UserTypeDefinition>();
    public DbSet<ViewingBooking> ViewingBookings => Set<ViewingBooking>();
    public DbSet<SavedListing> SavedListings => Set<SavedListing>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
    public DbSet<EnquiryMessage> EnquiryMessages => Set<EnquiryMessage>();
    public DbSet<TenantApplication> TenantApplications => Set<TenantApplication>();
    public DbSet<ApplicationDocument> ApplicationDocuments => Set<ApplicationDocument>();
    public DbSet<PropertyTerms> PropertyTerms => Set<PropertyTerms>();
    public DbSet<RentalPayment> RentalPayments => Set<RentalPayment>();
    public DbSet<ShortStayBooking> ShortStayBookings => Set<ShortStayBooking>();
    public DbSet<AiConversation> AiConversations => Set<AiConversation>();
    public DbSet<AiConversationMessage> AiConversationMessages => Set<AiConversationMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        ConfigureUser(modelBuilder);
        ConfigureProperty(modelBuilder);
        ConfigureListing(modelBuilder);
        ConfigurePropertyOwner(modelBuilder);
        ConfigureWallet(modelBuilder);
        ConfigureAgent(modelBuilder);
        ConfigureCaretaker(modelBuilder);
        ConfigureCustomer(modelBuilder);
        ConfigureCustomerProperty(modelBuilder);
        ConfigureDocument(modelBuilder);
        ConfigureOtpVerification(modelBuilder);
        ConfigureCategory(modelBuilder);
        ConfigureSubcategory(modelBuilder);
        ConfigureUnitType(modelBuilder);
        ConfigureOrganization(modelBuilder);
        ConfigureRoleDefinition(modelBuilder);
        ConfigureUserTypeDefinition(modelBuilder);
        ConfigureViewingBooking(modelBuilder);
        ConfigureSavedListing(modelBuilder);
        ConfigureEnquiry(modelBuilder);
        ConfigureEnquiryMessage(modelBuilder);
        ConfigureTenantApplication(modelBuilder);
        ConfigureApplicationDocument(modelBuilder);
        ConfigurePropertyTerms(modelBuilder);
        ConfigureRentalPayment(modelBuilder);
        ConfigureShortStayBooking(modelBuilder);
        ConfigureAiConversation(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var apartmentId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var houseId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var seedTimestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Superseded taxonomies (original placeholders + the 5-category classification) are kept
        // as soft-deleted rows rather than removed, so legacy listing references still resolve a
        // name. The live taxonomy is KenyaTaxonomySeed.
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = apartmentId,
                Name = "Apartment",
                Slug = "apartment",
                Description = "Apartment units for rent or sale",
                IsActive = false,
                DeletedAt = KenyaTaxonomySeed.SeedTimestamp,
                SortOrder = 1,
                CreatedAt = seedTimestamp,
                UpdatedAt = seedTimestamp
            },
            new Category
            {
                Id = houseId,
                Name = "House",
                Slug = "house",
                Description = "Stand-alone houses for rent or sale",
                IsActive = false,
                DeletedAt = KenyaTaxonomySeed.SeedTimestamp,
                SortOrder = 2,
                CreatedAt = seedTimestamp,
                UpdatedAt = seedTimestamp
            }
        );

        // ── Fixed real-estate classification taxonomy ──────────────────────────
        var catResidential = Guid.Parse("a1000000-0000-0000-0000-000000000001");
        var catOffice = Guid.Parse("a1000000-0000-0000-0000-000000000002");
        var catCommercialRetail = Guid.Parse("a1000000-0000-0000-0000-000000000003");
        var catIndustrialStorage = Guid.Parse("a1000000-0000-0000-0000-000000000004");
        var catFlexibleSpaces = Guid.Parse("a1000000-0000-0000-0000-000000000005");

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = catResidential, Name = "Residential", Slug = "residential", Description = "Homes and living spaces", IsActive = false, DeletedAt = KenyaTaxonomySeed.SeedTimestamp, SortOrder = 1, CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Category { Id = catOffice, Name = "Office", Slug = "office", Description = "Spaces designed for administrative work, professional services, and desk operations", IsActive = false, DeletedAt = KenyaTaxonomySeed.SeedTimestamp, SortOrder = 2, CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Category { Id = catCommercialRetail, Name = "Commercial & Retail", Slug = "commercial-retail", Description = "Spaces optimized for customer foot traffic, trading, displays, and sales", IsActive = false, DeletedAt = KenyaTaxonomySeed.SeedTimestamp, SortOrder = 3, CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Category { Id = catIndustrialStorage, Name = "Industrial & Storage", Slug = "industrial-storage", Description = "Facilities dedicated to inventory storage, logistics, cold chains, and distribution", IsActive = false, DeletedAt = KenyaTaxonomySeed.SeedTimestamp, SortOrder = 4, CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp },
            new Category { Id = catFlexibleSpaces, Name = "Flexible Spaces", Slug = "flexible-spaces", Description = "Versatile, specialized, or hourly-rented commercial assets", IsActive = false, DeletedAt = KenyaTaxonomySeed.SeedTimestamp, SortOrder = 5, CreatedAt = seedTimestamp, UpdatedAt = seedTimestamp }
        );

        // Subcategories are global (not geo-scoped) for this fixed taxonomy - Country/City left
        // blank; GET /subcategories/category/{id} filters only by CategoryId, not country/city.
        Subcategory Sub(string idSuffix, Guid categoryId, string name, string slug, string? description, int sortOrder) => new()
        {
            Id = Guid.Parse($"b1000000-0000-0000-0000-{idSuffix}"),
            CategoryId = categoryId,
            Name = name,
            Slug = slug,
            Description = description,
            Country = string.Empty,
            City = string.Empty,
            IsActive = false,
            DeletedAt = KenyaTaxonomySeed.SeedTimestamp,
            SortOrder = sortOrder,
            CreatedAt = seedTimestamp,
            UpdatedAt = seedTimestamp
        };

        modelBuilder.Entity<Subcategory>().HasData(
            // Residential
            Sub("000000000101", catResidential, "Studio Apartment", "studio-apartment", "Open-plan unit combining living, sleeping, and kitchenette", 1),
            Sub("000000000102", catResidential, "Bedsitter / Single Room", "bedsitter-single-room", "Compact unit with shared or integrated basic facilities", 2),
            Sub("000000000103", catResidential, "1-Bedroom Apartment", "1-bedroom-apartment", "1 enclosed bedroom + living area", 3),
            Sub("000000000104", catResidential, "2-Bedroom Apartment", "2-bedroom-apartment", "2 enclosed bedrooms + living area", 4),
            Sub("000000000105", catResidential, "3+ Bedroom Apartment", "3-plus-bedroom-apartment", "3 or more enclosed bedrooms", 5),
            Sub("000000000106", catResidential, "Penthouse", "penthouse", "Top-floor luxury unit with custom layout or terrace", 6),
            Sub("000000000107", catResidential, "Bungalow", "bungalow", "Single-story standalone house", 7),
            Sub("000000000108", catResidential, "Maisonette", "maisonette", "Two-story residential unit, often in a compound or town block", 8),
            Sub("000000000109", catResidential, "Townhouse / Villa", "townhouse-villa", "Multi-story attached or detached family home", 9),

            // Office
            Sub("000000000201", catOffice, "Private Office Suite", "private-office-suite", "Enclosed, dedicated workspace for a team or business", 1),
            Sub("000000000202", catOffice, "Open-Plan Office Floor", "open-plan-office-floor", "Full or partial open floor plate for custom fit-out", 2),
            Sub("000000000203", catOffice, "Shared Workspace / Co-Working Desk", "shared-workspace-co-working-desk", "Dedicated desk or hot-desk space", 3),
            Sub("000000000204", catOffice, "Meeting & Conference Room", "meeting-conference-room", "Bookable collaborative rooms or boardrooms", 4),

            // Commercial & Retail
            Sub("000000000301", catCommercialRetail, "Ground-Floor Shop", "ground-floor-shop", "Street-facing or prime lobby commercial store", 1),
            Sub("000000000302", catCommercialRetail, "Stall / Kiosk", "stall-kiosk", "Small-footprint retail pod or market stall", 2),
            Sub("000000000303", catCommercialRetail, "Showroom", "showroom", "Large open display space for vehicles, furniture, or heavy inventory", 3),
            Sub("000000000304", catCommercialRetail, "Commercial Building / Arcade", "commercial-building-arcade", "Multi-tenant commercial complex or shopping arcade block", 4),

            // Industrial & Storage
            Sub("000000000401", catIndustrialStorage, "Go-Down / Warehouse", "go-down-warehouse", "Large industrial space for logistics, general storage, or light manufacturing", 1),
            Sub("000000000402", catIndustrialStorage, "Store Room / Self-Storage", "store-room-self-storage", "Small-to-medium lock-up unit for general or personal inventory", 2),
            Sub("000000000403", catIndustrialStorage, "Refrigerated Storage / Cold Room", "refrigerated-storage-cold-room", "Temperature-controlled facility for perishables and pharmaceuticals", 3),
            Sub("000000000404", catIndustrialStorage, "Hazardous Materials (HazMat) Unit", "hazmat-unit", "Specialized storage compliant with dangerous goods handling", 4),
            Sub("000000000405", catIndustrialStorage, "Bonded Warehouse", "bonded-warehouse", "Customs-controlled secure storage", 5),

            // Flexible Spaces
            Sub("000000000501", catFlexibleSpaces, "Event & Function Space", "event-function-space", "Banquet halls, event grounds, and pop-up venues", 1),
            Sub("000000000502", catFlexibleSpaces, "Cloud Kitchen", "cloud-kitchen", "Delivery-only commercial cooking facility", 2),
            Sub("000000000503", catFlexibleSpaces, "Dark Store", "dark-store", "Fulfillment-only mini-hub for rapid e-commerce/grocery delivery", 3),
            Sub("000000000504", catFlexibleSpaces, "Parking Bay & Garage", "parking-bay-garage", "Rented vehicle parking slot or private lock-up garage", 4)
        );

        var (kenyaCategories, kenyaSubcategories, kenyaUnitTypes) = KenyaTaxonomySeed.Build();
        modelBuilder.Entity<Category>().HasData(kenyaCategories);
        modelBuilder.Entity<Subcategory>().HasData(kenyaSubcategories);
        modelBuilder.Entity<UnitType>().HasData(kenyaUnitTypes);

        var ownerId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var walletId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var userId = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var orgId = Guid.Parse("77777777-7777-7777-7777-777777777777");

        modelBuilder.Entity<Organization>().HasData(
            new Organization
            {
                Id = orgId,
                Name = "StayHere Operations Ltd",
                Type = OrganizationType.Company,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = userId,
                Email = "admin@stayhere.com",
                FullName = "StayHere Global Admin",
                Roles = new List<UserRole> { UserRole.Admin, UserRole.PropertyOwner },
                Type = UserType.Individual,
                OrganizationId = orgId,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<PropertyOwner>().HasData(
            new PropertyOwner
            {
                Id = ownerId,
                UserId = userId,
                FullName = "StayHere Master Owner",
                Email = "owner@stayhere.com",
                Phone = "+254700000000",
                WalletId = walletId,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Wallet>().HasData(
            new Wallet
            {
                Id = walletId,
                PropertyOwnerId = ownerId,
                Balance = 0,
                Currency = "KES",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        var propertyId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        modelBuilder.Entity<Property>().HasData(
            new
            {
                Id = propertyId,
                PropertyCode = "PROP-001",
                BuildingName = "StayHere Heights",
                Description = "Luxury living in the heart of the city",
                TotalUnits = 50,
                TotalFloors = 10,
                YearBuilt = (int?)null,
                PrimaryImageUrl = (string?)null,
                Images = new List<string>(),
                SharedAmenities = new List<string>(),
                Rules = new List<HouseRule>(),
                StructuredImages = PropertyImages.Empty(),
                OwnerId = ownerId,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seeding owned types (Location) for Property
        modelBuilder.Entity<Property>().OwnsOne(p => p.Location).HasData(
            new
            {
                PropertyId = propertyId,
                Country = "Kenya",
                County = "Nairobi",
                City = "Nairobi",
                Suburb = "Westlands",
                Street = "Waiyaki Way",
                Latitude = -1.2633,
                Longitude = 36.8045
            }
        );
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        var roleListComparer = new ValueComparer<List<UserRole>>(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20).HasConversion(NullablePhoneConverter);
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(255);
            entity.Property(e => e.EntraObjectId).HasColumnName("entra_object_id").HasMaxLength(255);
            entity.Property(e => e.Roles).HasColumnName("roles")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<UserRole>>(v, (JsonSerializerOptions?)null) ?? new List<UserRole>())
                .Metadata.SetValueComparer(roleListComparer);
            entity.Property(e => e.Type).HasColumnName("user_type").HasConversion<string>();
            entity.Property(e => e.OrganizationId).HasColumnName("organization_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.LastLogin).HasColumnName("last_login");
            
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.PhoneNumber);
            entity.HasIndex(e => e.EntraObjectId);
            entity.HasIndex(e => e.OrganizationId);

            entity.HasOne(e => e.Organization)
                .WithMany(o => o.StaffMembers)
                .HasForeignKey(e => e.OrganizationId);
        });
    }

    private static void ConfigureOrganization(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable("organizations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.RegistrationNumber).HasColumnName("registration_number").HasMaxLength(100);
            entity.Property(e => e.TaxId).HasColumnName("tax_id").HasMaxLength(100);
            entity.Property(e => e.Website).HasColumnName("website").HasMaxLength(255);
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(20).HasConversion(NullablePhoneConverter);
            entity.Property(e => e.ContactEmail).HasColumnName("contact_email").HasMaxLength(255);
            entity.Property(e => e.Type).HasColumnName("org_type").HasConversion<string>();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.RegistrationNumber).IsUnique();
        });
    }

    private static void ConfigureProperty(ModelBuilder modelBuilder)
    {
        var stringListComparer = new ValueComparer<List<string>>(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        var houseRuleListComparer = new ValueComparer<List<HouseRule>>(
            (c1, c2) => JsonSerializer.Serialize(c1, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(c2, (JsonSerializerOptions?)null),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, (v.Type + v.Description).GetHashCode())),
            c => c.Select(r => new HouseRule(r.Type, r.Description)).ToList());

        var propertyImagesComparer = new ValueComparer<PropertyImages>(
            (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions?)null),
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null).GetHashCode(),
            v => JsonSerializer.Deserialize<PropertyImages>(JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!);

        modelBuilder.Entity<Property>(entity =>
        {
            entity.ToTable("properties");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyCode).HasColumnName("property_code").HasMaxLength(20).IsRequired();
            entity.Property(e => e.BuildingName).HasColumnName("building_name").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.TotalUnits).HasColumnName("total_units");
            entity.Property(e => e.TotalFloors).HasColumnName("total_floors");
            entity.Property(e => e.YearBuilt).HasColumnName("year_built");
            entity.Property(e => e.PrimaryImageUrl).HasColumnName("primary_image_url").HasMaxLength(500);
            entity.Property(e => e.Images).HasColumnName("images")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(stringListComparer);
            entity.Property(e => e.SharedAmenities).HasColumnName("shared_amenities").HasColumnType("text")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(stringListComparer);
            entity.Property(e => e.Rules).HasColumnName("rules").HasColumnType("text")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? new List<HouseRule>() : JsonSerializer.Deserialize<List<HouseRule>>(v, (JsonSerializerOptions?)null) ?? new List<HouseRule>())
                .Metadata.SetValueComparer(houseRuleListComparer);
            entity.Property(e => e.StructuredImages).HasColumnName("images_structured").HasColumnType("text")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? PropertyImages.Empty() : JsonSerializer.Deserialize<PropertyImages>(v, (JsonSerializerOptions?)null) ?? PropertyImages.Empty())
                .Metadata.SetValueComparer(propertyImagesComparer);
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            entity.OwnsOne(e => e.Location, location =>
            {
                location.Property(l => l.Country).HasColumnName("location_country").HasMaxLength(100).IsRequired();
                location.Property(l => l.County).HasColumnName("location_county").HasMaxLength(100).IsRequired();
                location.Property(l => l.City).HasColumnName("location_city").HasMaxLength(100).IsRequired();
                location.Property(l => l.Suburb).HasColumnName("location_suburb").HasMaxLength(100);
                location.Property(l => l.Street).HasColumnName("location_street").HasMaxLength(255);
                location.Property(l => l.Latitude).HasColumnName("location_latitude");
                location.Property(l => l.Longitude).HasColumnName("location_longitude");
            });

            entity.HasIndex(e => e.PropertyCode).IsUnique();
            entity.HasIndex(e => e.OwnerId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.SubcategoryId);
            entity.HasIndex(e => e.DeletedAt);
        });
    }

    private static void ConfigureListing(ModelBuilder modelBuilder)
    {
        var stringListComparer = new ValueComparer<List<string>>(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        var listingImagesComparer = new ValueComparer<ListingImages>(
            (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions?)null),
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null).GetHashCode(),
            v => JsonSerializer.Deserialize<ListingImages>(JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!);

        var floorPlanComparer = new ValueComparer<ListingFloorPlan?>(
            (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions?)null),
            v => v == null ? 0 : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null).GetHashCode(),
            v => v == null ? null : JsonSerializer.Deserialize<ListingFloorPlan>(JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null));

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.ToTable("listings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingCode).HasColumnName("listing_code").HasMaxLength(20).IsRequired();
            entity.Property(e => e.PropertyId).HasColumnName("property_id");
            entity.Property(e => e.UnitNumber).HasColumnName("unit_number").HasMaxLength(20).IsRequired();
            entity.Property(e => e.FloorNumber).HasColumnName("floor_number");
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Price).HasColumnName("price").HasPrecision(18, 2);
            entity.Property(e => e.PriceCurrency).HasColumnName("price_currency").HasMaxLength(3).HasDefaultValue("KES");
            entity.Property(e => e.PropertyType).HasColumnName("property_type").HasConversion<string>();
            entity.Property(e => e.ListingType).HasColumnName("listing_type").HasConversion<string>();
            entity.Property(e => e.Tenure).HasColumnName("tenure").HasConversion<string>();
            entity.Property(e => e.Bedrooms).HasColumnName("bedrooms");
            entity.Property(e => e.Bathrooms).HasColumnName("bathrooms");
            entity.Property(e => e.IsFurnished).HasColumnName("is_furnished");
            entity.Property(e => e.Amenities).HasColumnName("amenities")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(stringListComparer);
            entity.Property(e => e.Images).HasColumnName("images")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(stringListComparer);
            entity.Property(e => e.StructuredImages).HasColumnName("images_structured").HasColumnType("text")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? ListingImages.Empty() : JsonSerializer.Deserialize<ListingImages>(v, (JsonSerializerOptions?)null) ?? ListingImages.Empty())
                .Metadata.SetValueComparer(listingImagesComparer);
            entity.Property(e => e.FloorPlan).HasColumnName("floor_plan").HasColumnType("text")
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v) ? null : JsonSerializer.Deserialize<ListingFloorPlan>(v, (JsonSerializerOptions?)null))
                .Metadata.SetValueComparer(floorPlanComparer);
            entity.Property(e => e.PrimaryImageUrl).HasColumnName("primary_image_url").HasMaxLength(500);
            entity.Property(e => e.SizeSqft).HasColumnName("size_sqft");
            entity.Property(e => e.YearBuilt).HasColumnName("year_built");
            entity.Property(e => e.Developer).HasColumnName("developer").HasMaxLength(255);
            entity.Property(e => e.AvailabilityStatus).HasColumnName("availability_status").HasConversion<string>();
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.AgentId).HasColumnName("agent_id");
            entity.Property(e => e.CaretakerId).HasColumnName("caretaker_id");
            entity.Property(e => e.ListedDate).HasColumnName("listed_date");
            entity.Property(e => e.Views).HasColumnName("views").HasDefaultValue(0);
            entity.Property(e => e.Rating).HasColumnName("rating").HasPrecision(3, 2).HasDefaultValue(0);
            entity.Property(e => e.RatingCount).HasColumnName("rating_count").HasDefaultValue(0);
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
            entity.Property(e => e.UnitTypeId).HasColumnName("unit_type_id");
            entity.Property(e => e.IsFeatured).HasColumnName("is_featured").HasDefaultValue(false);
            entity.Property(e => e.RecommendedScore).HasColumnName("recommended_score").HasPrecision(3, 2).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");

            var embeddingComparer = new ValueComparer<float[]?>(
                (a, b) => a == b || (a != null && b != null && a.SequenceEqual(b)),
                v => v == null ? 0 : v.Aggregate(0, (hash, x) => HashCode.Combine(hash, x.GetHashCode())),
                v => v == null ? null : (float[])v.Clone());

            entity.Property(e => e.Embedding)
                .HasColumnName("embedding")
                .HasColumnType($"vector({StayHereEmbeddingDimensions.Default})")
                .HasConversion(new ValueConverter<float[]?, Vector?>(
                    v => v == null ? null : new Vector(v),
                    v => v == null ? null : v.ToArray()))
                .Metadata.SetValueComparer(embeddingComparer);

            entity.OwnsOne(e => e.Location, location =>
            {
                location.Property(l => l.Country).HasColumnName("location_country").HasMaxLength(100).IsRequired();
                location.Property(l => l.County).HasColumnName("location_county").HasMaxLength(100).IsRequired();
                location.Property(l => l.City).HasColumnName("location_city").HasMaxLength(100).IsRequired();
                location.Property(l => l.Suburb).HasColumnName("location_suburb").HasMaxLength(100);
                location.Property(l => l.Street).HasColumnName("location_street").HasMaxLength(255);
                location.Property(l => l.Latitude).HasColumnName("location_latitude");
                location.Property(l => l.Longitude).HasColumnName("location_longitude");
            });
            entity.OwnsOne(e => e.Owner, owner =>
            {
                owner.Property(o => o.Name).HasColumnName("owner_name").HasMaxLength(255).IsRequired();
                owner.Property(o => o.Phone).HasColumnName("owner_phone").HasMaxLength(20).IsRequired().HasConversion(PhoneConverter);
                owner.Property(o => o.Email).HasColumnName("owner_email").HasMaxLength(255);
            });
            entity.OwnsOne(e => e.Agent, agent =>
            {
                agent.Property(a => a.Name).HasColumnName("agent_name").HasMaxLength(255);
                agent.Property(a => a.Phone).HasColumnName("agent_phone").HasMaxLength(20).HasConversion(PhoneConverter);
                agent.Property(a => a.Email).HasColumnName("agent_email").HasMaxLength(255);
            });
            entity.OwnsOne(e => e.Caretaker, ct =>
            {
                ct.Property(c => c.Name).HasColumnName("caretaker_name").HasMaxLength(255);
                ct.Property(c => c.Phone).HasColumnName("caretaker_phone").HasMaxLength(20).HasConversion(PhoneConverter);
                ct.Property(c => c.Email).HasColumnName("caretaker_email").HasMaxLength(255);
            });

            entity.HasIndex(e => e.ListingCode).IsUnique();
            entity.HasIndex(e => e.PropertyId);
            entity.HasIndex(e => e.OwnerId);
            entity.HasIndex(e => e.AgentId);
            entity.HasIndex(e => e.CaretakerId);
            entity.HasIndex(e => e.PropertyType);
            entity.HasIndex(e => e.ListingType);
            entity.HasIndex(e => e.Tenure);
            entity.HasIndex(e => e.AvailabilityStatus);
            entity.HasIndex(e => e.IsFeatured);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.SubcategoryId);
            entity.HasIndex(e => e.UnitTypeId);
            entity.HasIndex(e => e.DeletedAt);
        });
    }

    private static void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FirstName).HasColumnName("first_name").HasMaxLength(100);
            entity.Property(e => e.LastName).HasColumnName("last_name").HasMaxLength(100);
            entity.Property(e => e.DisplayName).HasColumnName("display_name").HasMaxLength(150);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).HasConversion(NullablePhoneConverter);
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.AddressLine).HasColumnName("address_line").HasMaxLength(255);
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.IdType).HasColumnName("id_type").HasMaxLength(50);
            entity.Property(e => e.IdNumberEncrypted).HasColumnName("id_number_encrypted");
            entity.Property(e => e.KycStatus).HasColumnName("kyc_status").HasMaxLength(50);
            entity.Property(e => e.PreferredLanguage).HasColumnName("preferred_language").HasMaxLength(10);
            entity.Property(e => e.PreferredCurrency).HasColumnName("preferred_currency").HasMaxLength(3);
            entity.Property(e => e.ProfilePhotoUrl).HasColumnName("profile_photo_url");
            entity.Property(e => e.NotificationPreferencesJson).HasColumnName("notification_preferences").HasColumnType("jsonb");
            entity.Property(e => e.AccountStatus).HasColumnName("account_status").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Phone);
            entity.HasIndex(e => e.CountryId);
            entity.HasIndex(e => e.CityId);
        });
    }

    private static void ConfigureCustomerProperty(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerProperty>(entity =>
        {
            entity.ToTable("customer_properties");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.RelationshipType).HasColumnName("relationship_type").HasMaxLength(20);
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.AgreedPrice).HasColumnName("agreed_price").HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3);
            entity.Property(e => e.UnitNumber).HasColumnName("unit_number").HasMaxLength(20);
            entity.Property(e => e.FloorNumber).HasColumnName("floor_number").HasMaxLength(20);
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.ListingId);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Properties)
                .HasForeignKey(e => e.CustomerId);
        });
    }

    private static void ConfigureDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("documents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type").HasMaxLength(50);
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.DocumentType).HasColumnName("document_type").HasMaxLength(50);
            entity.Property(e => e.FileUrl).HasColumnName("file_url");
            entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at");

            entity.HasIndex(e => new { e.EntityType, e.EntityId });
        });
    }

    private static void ConfigurePropertyOwner(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PropertyOwner>(entity =>
        {
            entity.ToTable("property_owners");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired().HasConversion(PhoneConverter);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(e => e.WalletId).HasColumnName("wallet_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Phone);
            entity.HasIndex(e => e.UserId);
        });
    }

    private static void ConfigureWallet(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.ToTable("wallets");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyOwnerId).HasColumnName("property_owner_id");
            entity.Property(e => e.Balance).HasColumnName("balance").HasPrecision(18, 2).HasDefaultValue(0);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("KES");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.PropertyOwnerId).IsUnique();
        });
    }

    private static void ConfigureAgent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.ToTable("agents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyOwnerId).HasColumnName("property_owner_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired().HasConversion(PhoneConverter);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.PropertyOwnerId);
        });
    }

    private static void ConfigureCaretaker(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Caretaker>(entity =>
        {
            entity.ToTable("caretakers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyOwnerId).HasColumnName("property_owner_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired().HasConversion(PhoneConverter);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.PropertyOwnerId);
        });
    }

    private static void ConfigureOtpVerification(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OtpVerification>(entity =>
        {
            entity.ToTable("otp_verifications");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Target).HasColumnName("target").HasMaxLength(255);
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(100);
            entity.Property(e => e.Expiry).HasColumnName("expiry");
            entity.Property(e => e.IsUsed).HasColumnName("is_used");
            entity.Property(e => e.Attempts).HasColumnName("attempts");
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<string>();
            entity.HasIndex(e => new { e.Target, e.IsUsed });
        });
    }

    private static void ConfigureRoleDefinition(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoleDefinition>(entity =>
        {
            entity.ToTable("role_definitions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.Name).IsUnique();
        });
    }

    private static void ConfigureUserTypeDefinition(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserTypeDefinition>(entity =>
        {
            entity.ToTable("user_type_definitions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.Name).IsUnique();
        });
    }

    private static void ConfigureViewingBooking(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ViewingBooking>(entity =>
        {
            entity.ToTable("viewing_bookings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.PreferredDate).HasColumnName("preferred_date");
            entity.Property(e => e.PreferredTime).HasColumnName("preferred_time").HasMaxLength(10);
            entity.Property(e => e.ViewingType).HasColumnName("viewing_type").HasMaxLength(20).HasDefaultValue("Physical");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(30).HasDefaultValue("Pending");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.OwnerNotes).HasColumnName("owner_notes");
            entity.Property(e => e.MeetingLink).HasColumnName("meeting_link").HasMaxLength(500);
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
        });
    }

    private static void ConfigureSavedListing(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavedListing>(entity =>
        {
            entity.ToTable("saved_listings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => new { e.CustomerId, e.ListingId }).IsUnique();
        });
    }

    private static void ConfigureEnquiry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enquiry>(entity =>
        {
            entity.ToTable("enquiries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Open");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.LastMessageAt).HasColumnName("last_message_at");
            entity.Property(e => e.LastMessagePreview).HasColumnName("last_message_preview").HasMaxLength(160);
            entity.Property(e => e.CustomerLastReadAt).HasColumnName("customer_last_read_at");
            entity.Property(e => e.OwnerLastReadAt).HasColumnName("owner_last_read_at");
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.OwnerId);
            entity.HasIndex(e => new { e.ListingId, e.CustomerId }).IsUnique();
        });
    }

    private static void ConfigureEnquiryMessage(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EnquiryMessage>(entity =>
        {
            entity.ToTable("enquiry_messages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EnquiryId).HasColumnName("enquiry_id");
            entity.Property(e => e.SenderRole).HasColumnName("sender_role").HasMaxLength(20);
            entity.Property(e => e.SenderUserId).HasColumnName("sender_user_id");
            entity.Property(e => e.Body).HasColumnName("body").HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasIndex(e => e.EnquiryId);
        });
    }

    private static void ConfigureTenantApplication(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TenantApplication>(entity =>
        {
            entity.ToTable("tenant_applications");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.ViewingBookingId).HasColumnName("viewing_booking_id");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(40).HasDefaultValue("PendingApproval");
            entity.Property(e => e.RejectionReason).HasColumnName("rejection_reason");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedBy).HasColumnName("reviewed_by").HasMaxLength(255);
            entity.Property(e => e.TermsAcceptedAt).HasColumnName("terms_accepted_at");
            entity.Property(e => e.DigitalSignatureUrl).HasColumnName("digital_signature_url").HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            // Partial unique index instead of a plain composite one: at most one non-terminal
            // (not Cancelled/Rejected) application per listing+customer, enforced by the database
            // itself rather than only by the check-then-insert logic in ApplicationFunctions.Create,
            // which had a race-condition window under concurrent requests.
            entity.HasIndex(e => new { e.ListingId, e.CustomerId })
                .IsUnique()
                .HasFilter("status NOT IN ('Cancelled', 'Rejected')")
                .HasDatabaseName("ix_tenant_applications_active_listing_customer");
        });
    }

    private static void ConfigureApplicationDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationDocument>(entity =>
        {
            entity.ToTable("application_documents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            // Nullable: a row belongs to EITHER a TenantApplication OR a ShortStayBooking, never
            // both - enforced in application code at the two POST .../documents endpoints, same
            // as RentalPayment's ApplicationId/ShortStayBookingId pair below.
            entity.Property(e => e.ApplicationId).HasColumnName("application_id").IsRequired(false);
            entity.Property(e => e.ShortStayBookingId).HasColumnName("short_stay_booking_id").IsRequired(false);
            entity.Property(e => e.DocumentType).HasColumnName("document_type").HasMaxLength(50);
            entity.Property(e => e.FileUrl).HasColumnName("file_url").HasMaxLength(500);
            entity.Property(e => e.FileName).HasColumnName("file_name").HasMaxLength(255);
            entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at");
            entity.HasIndex(e => e.ApplicationId);
            entity.HasIndex(e => e.ShortStayBookingId);
            entity.HasIndex(e => e.DocumentType);

            entity.HasOne(e => e.Application)
                .WithMany(a => a.Documents)
                .HasForeignKey(e => e.ApplicationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ShortStayBooking)
                .WithMany(b => b.Documents)
                .HasForeignKey(e => e.ShortStayBookingId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurePropertyTerms(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PropertyTerms>(entity =>
        {
            entity.ToTable("property_terms");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255);
            entity.Property(e => e.TermsContent).HasColumnName("terms_content");
            entity.Property(e => e.HouseRules).HasColumnName("house_rules");
            entity.Property(e => e.PaymentTerms).HasColumnName("payment_terms");
            entity.Property(e => e.NoticePeriod).HasColumnName("notice_period").HasMaxLength(50);
            entity.Property(e => e.PetPolicy).HasColumnName("pet_policy").HasMaxLength(500);
            entity.Property(e => e.MaintenancePolicy).HasColumnName("maintenance_policy");
            entity.Property(e => e.SecurityDepositTerms).HasColumnName("security_deposit_terms");
            entity.Property(e => e.MinimumLeasePeriod).HasColumnName("min_lease_period").HasMaxLength(50);
            entity.Property(e => e.SecurityDeposit).HasColumnName("security_deposit").HasPrecision(18, 2);
            entity.Property(e => e.WaterDeposit).HasColumnName("water_deposit").HasPrecision(18, 2);
            entity.Property(e => e.ElectricityDeposit).HasColumnName("electricity_deposit").HasPrecision(18, 2);
            entity.Property(e => e.TokenDeposit).HasColumnName("token_deposit").HasPrecision(18, 2);
            entity.Property(e => e.GarbageDeposit).HasColumnName("garbage_deposit").HasPrecision(18, 2);
            entity.Property(e => e.AdminFee).HasColumnName("admin_fee").HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("KES");
            entity.Property(e => e.MpesaPaybill).HasColumnName("mpesa_paybill").HasMaxLength(20);
            entity.Property(e => e.MpesaTill).HasColumnName("mpesa_till").HasMaxLength(20);
            entity.Property(e => e.MpesaAccountNumber).HasColumnName("mpesa_account_number").HasMaxLength(50);
            entity.Property(e => e.BankName).HasColumnName("bank_name").HasMaxLength(100);
            entity.Property(e => e.BankAccountName).HasColumnName("bank_account_name").HasMaxLength(255);
            entity.Property(e => e.BankAccountNumber).HasColumnName("bank_account_number").HasMaxLength(50);
            entity.Property(e => e.BankBranch).HasColumnName("bank_branch").HasMaxLength(100);
            entity.Property(e => e.PaymentInstructions).HasColumnName("payment_instructions");
            entity.Property(e => e.OnboardingInstructions).HasColumnName("onboarding_instructions");
            entity.Property(e => e.AccessInstructions).HasColumnName("access_instructions");
            entity.Property(e => e.ItemsToCarry).HasColumnName("items_to_carry");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => new { e.ListingId, e.IsActive });
        });
    }

    private static void ConfigureRentalPayment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RentalPayment>(entity =>
        {
            entity.ToTable("rental_payments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            // ApplicationId/ShortStayBookingId are both nullable: C2B payments may arrive before
            // either can be matched, and exactly one (or neither, until matched) is ever set.
            entity.Property(e => e.ApplicationId).HasColumnName("application_id").IsRequired(false);
            entity.Property(e => e.ShortStayBookingId).HasColumnName("short_stay_booking_id").IsRequired(false);

            entity.Property(e => e.PaymentType).HasColumnName("payment_type").HasMaxLength(40);
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("KES");
            entity.Property(e => e.Method).HasColumnName("method").HasMaxLength(30);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(30).HasDefaultValue("Initiated");

            // Transaction source discriminator
            entity.Property(e => e.TransactionSource).HasColumnName("transaction_source").HasMaxLength(30);

            // STK Push fields
            entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
            entity.Property(e => e.MerchantRequestId).HasColumnName("merchant_request_id").HasMaxLength(100);
            entity.Property(e => e.MpesaCheckoutRequestId).HasColumnName("mpesa_checkout_request_id").HasMaxLength(100);
            entity.Property(e => e.MpesaReceiptNumber).HasColumnName("mpesa_receipt_number").HasMaxLength(50);

            // C2B / shared M-Pesa fields
            entity.Property(e => e.MpesaTransactionId).HasColumnName("mpesa_transaction_id").HasMaxLength(50);
            entity.Property(e => e.BusinessShortCode).HasColumnName("business_short_code").HasMaxLength(20);
            entity.Property(e => e.BillRefNumber).HasColumnName("bill_ref_number").HasMaxLength(100);
            entity.Property(e => e.InvoiceNumber).HasColumnName("invoice_number").HasMaxLength(100);
            entity.Property(e => e.OrgAccountBalance).HasColumnName("org_account_balance").HasPrecision(18, 2);

            // Payer identity from C2B
            entity.Property(e => e.PayerFirstName).HasColumnName("payer_first_name").HasMaxLength(100);
            entity.Property(e => e.PayerMiddleName).HasColumnName("payer_middle_name").HasMaxLength(100);
            entity.Property(e => e.PayerLastName).HasColumnName("payer_last_name").HasMaxLength(100);
            entity.Property(e => e.MpesaTransactionDate).HasColumnName("mpesa_transaction_date").HasMaxLength(20);

            // General fields
            entity.Property(e => e.Reference).HasColumnName("reference").HasMaxLength(100);
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.RawCallbackPayload).HasColumnName("raw_callback_payload");
            entity.Property(e => e.InitiatedAt).HasColumnName("initiated_at");
            entity.Property(e => e.ConfirmedAt).HasColumnName("confirmed_at");

            // Resolved routing - denormalized for reconciliation reporting (see RentalPayment.cs).
            entity.Property(e => e.ListingId).HasColumnName("listing_id").IsRequired(false);
            entity.Property(e => e.ListingCode).HasColumnName("listing_code").HasMaxLength(20);
            entity.Property(e => e.OwnerId).HasColumnName("owner_id").IsRequired(false);
            entity.Property(e => e.AccountReferenceSent).HasColumnName("account_reference_sent").HasMaxLength(20);

            entity.HasIndex(e => e.ApplicationId);
            entity.HasIndex(e => e.ShortStayBookingId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.TransactionSource);
            entity.HasIndex(e => e.MpesaCheckoutRequestId);
            entity.HasIndex(e => e.MpesaTransactionId).IsUnique()
                .HasFilter("mpesa_transaction_id IS NOT NULL");
            entity.HasIndex(e => e.BillRefNumber);
            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => e.OwnerId);

            entity.HasOne(e => e.Application)
                .WithMany(a => a.Payments)
                .HasForeignKey(e => e.ApplicationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ShortStayBooking)
                .WithMany(b => b.Payments)
                .HasForeignKey(e => e.ShortStayBookingId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureShortStayBooking(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortStayBooking>(entity =>
        {
            entity.ToTable("short_stay_bookings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ListingId).HasColumnName("listing_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CheckInDate).HasColumnName("check_in_date");
            entity.Property(e => e.CheckOutDate).HasColumnName("check_out_date");
            entity.Property(e => e.GuestName).HasColumnName("guest_name").HasMaxLength(255);
            entity.Property(e => e.GuestPhone).HasColumnName("guest_phone").HasMaxLength(20);
            entity.Property(e => e.GuestEmail).HasColumnName("guest_email").HasMaxLength(255);
            entity.Property(e => e.NumberOfGuests).HasColumnName("number_of_guests").HasDefaultValue(1);
            entity.Property(e => e.SpecialRequests).HasColumnName("special_requests");
            entity.Property(e => e.BookingFeeAmount).HasColumnName("booking_fee_amount").HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("KES");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(30).HasDefaultValue("PendingPayment");
            entity.Property(e => e.CancellationReason).HasColumnName("cancellation_reason");
            entity.Property(e => e.DocumentsSubmittedAt).HasColumnName("documents_submitted_at");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.ConfirmedAt).HasColumnName("confirmed_at");

            entity.HasIndex(e => e.ListingId);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            // Drives the availability query: "which bookings for this listing currently block
            // dates" filters on (ListingId, Status) then scans the date columns.
            entity.HasIndex(e => new { e.ListingId, e.Status });

            entity.HasOne(e => e.Listing)
                .WithMany()
                .HasForeignKey(e => e.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureAiConversation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiConversation>(entity =>
        {
            entity.ToTable("ai_conversations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(64);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.UpdatedAt);
            entity.HasIndex(e => new { e.UserId, e.UpdatedAt });
        });

        modelBuilder.Entity<AiConversationMessage>(entity =>
        {
            entity.ToTable("ai_conversation_messages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(64);
            entity.Property(e => e.ConversationId).HasColumnName("conversation_id").HasMaxLength(64).IsRequired();
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.ToolCallsJson).HasColumnName("tool_calls_json");
            entity.Property(e => e.ToolCallId).HasColumnName("tool_call_id").HasMaxLength(64);
            entity.Property(e => e.ToolName).HasColumnName("tool_name").HasMaxLength(100);
            entity.Property(e => e.Timestamp).HasColumnName("timestamp");

            entity.HasIndex(e => new { e.ConversationId, e.Timestamp });

            entity.HasOne<AiConversation>()
                .WithMany(c => c.Messages)
                .HasForeignKey(e => e.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureCategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Slug).HasColumnName("slug").HasMaxLength(100);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasColumnName("icon_url").HasMaxLength(500);
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => e.Slug).IsUnique().HasFilter("slug IS NOT NULL AND deleted_at IS NULL");
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DeletedAt);
        });
    }

    private static void ConfigureSubcategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subcategory>(entity =>
        {
            entity.ToTable("subcategories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Slug).HasColumnName("slug").HasMaxLength(100);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasColumnName("icon_url").HasMaxLength(500);
            entity.Property(e => e.Country).HasColumnName("country").HasMaxLength(100).IsRequired();
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100).IsRequired();
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.Country);
            entity.HasIndex(e => e.City);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => new { e.Country, e.City });
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasIndex(e => e.DeletedAt);
        });
    }

    private static void ConfigureUnitType(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UnitType>(entity =>
        {
            entity.ToTable("unit_types");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Slug).HasColumnName("slug").HasMaxLength(100);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasColumnName("icon_url").HasMaxLength(500);
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.HasOne<Subcategory>().WithMany().HasForeignKey(e => e.SubcategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.SubcategoryId);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DeletedAt);
        });
    }
}
