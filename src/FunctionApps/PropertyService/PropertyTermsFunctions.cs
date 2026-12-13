using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StayHere.Domain.Entities;
using StayHere.Infrastructure.Persistence;
using StayHere.Shared.Attributes;

namespace StayHere.PropertyService.Functions;

/// <summary>
/// Property Terms endpoints.
///
/// POST  /listings/{listingId}/terms           Create or replace terms for a listing [PropertyOwner, PropertyManager, Admin]
/// PUT   /listings/{listingId}/terms/{id}      Update existing terms                 [PropertyOwner, PropertyManager, Admin]
/// GET   /listings/{listingId}/terms           Get active terms for a listing        [AllowAnonymous]
/// GET   /terms/{id}                           Get specific terms by ID              [AllowAnonymous]
/// DELETE /terms/{id}                          Delete terms                          [PropertyOwner, PropertyManager, Admin]
/// </summary>
public class PropertyTermsFunctions
{
    private readonly StayHereDbContext _db;
    private readonly ILogger<PropertyTermsFunctions> _log;
    private readonly IConfiguration _configuration;
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    public PropertyTermsFunctions(StayHereDbContext db, ILogger<PropertyTermsFunctions> log, IConfiguration configuration)
    {
        _db = db; _log = log; _configuration = configuration;
    }

    // ── Create / replace terms ─────────────────────────────────────────────────
    [Function("CreatePropertyTerms")]
    [Authorize("PropertyOwner", "PropertyManager", "Admin")]
    public async Task<HttpResponseData> Create(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "listings/{listingId:guid}/terms")] HttpRequestData req,
        Guid listingId)
    {
        try
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var dto = JsonSerializer.Deserialize<UpsertTermsRequest>(body, _json);
            if (dto == null) return await Error(req, HttpStatusCode.BadRequest, "Request body required.");

            // Deactivate existing active terms for this listing
            var existing = await _db.PropertyTerms
                .Where(t => t.ListingId == listingId && t.IsActive)
                .ToListAsync();
            existing.ForEach(t => t.IsActive = false);

            var terms = MapToEntity(dto, listingId);
            _db.PropertyTerms.Add(terms);
            await _db.SaveChangesAsync();
            return await Json(req, HttpStatusCode.Created, await ToDtoAsync(terms));
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error creating property terms");
            return await Error(req, HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    // ── Update terms ───────────────────────────────────────────────────────────
    [Function("UpdatePropertyTerms")]
    [Authorize("PropertyOwner", "PropertyManager", "Admin")]
    public async Task<HttpResponseData> Update(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "listings/{listingId:guid}/terms/{id:guid}")] HttpRequestData req,
        Guid listingId, Guid id)
    {
        var terms = await _db.PropertyTerms.FindAsync(id);
        if (terms == null || terms.ListingId != listingId)
            return await Error(req, HttpStatusCode.NotFound, "Terms not found.");

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var dto = JsonSerializer.Deserialize<UpsertTermsRequest>(body, _json);
        if (dto == null) return await Error(req, HttpStatusCode.BadRequest, "Request body required.");

        ApplyUpdate(dto, terms);
        await _db.SaveChangesAsync();
        return await Json(req, HttpStatusCode.OK, await ToDtoAsync(terms));
    }

    // ── Get active terms for listing ───────────────────────────────────────────
    [Function("GetListingTerms")]
    public async Task<HttpResponseData> GetByListing(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "listings/{listingId:guid}/terms")] HttpRequestData req,
        Guid listingId)
    {
        var terms = await _db.PropertyTerms
            .Where(t => t.ListingId == listingId && t.IsActive)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

        if (terms == null) return req.CreateResponse(HttpStatusCode.NoContent);
        return await Json(req, HttpStatusCode.OK, await ToDtoAsync(terms));
    }

    // ── Get terms by ID ────────────────────────────────────────────────────────
    [Function("GetTermsById")]
    public async Task<HttpResponseData> GetById(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "terms/{id:guid}")] HttpRequestData req,
        Guid id)
    {
        var terms = await _db.PropertyTerms.FindAsync(id);
        if (terms == null) return await Error(req, HttpStatusCode.NotFound, "Terms not found.");
        return await Json(req, HttpStatusCode.OK, await ToDtoAsync(terms));
    }

    // ── Deactivate terms ──────────────────────────────────────────────────────
    [Function("DeletePropertyTerms")]
    [Authorize("PropertyOwner", "PropertyManager", "Admin")]
    public async Task<HttpResponseData> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "terms/{id:guid}")] HttpRequestData req,
        Guid id)
    {
        var terms = await _db.PropertyTerms.FindAsync(id);
        if (terms == null) return await Error(req, HttpStatusCode.NotFound, "Terms not found.");
        terms.IsActive = false;
        terms.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return await Json(req, HttpStatusCode.OK, new { message = "Deactivated successfully" });
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static PropertyTerms MapToEntity(UpsertTermsRequest dto, Guid listingId) => new()
    {
        Id = Guid.NewGuid(),
        ListingId = listingId,
        Title = dto.Title ?? "Tenancy Terms & Conditions",
        TermsContent = dto.TermsContent,
        HouseRules = dto.HouseRules,
        PaymentTerms = dto.PaymentTerms,
        NoticePeriod = dto.NoticePeriod,
        PetPolicy = dto.PetPolicy,
        MaintenancePolicy = dto.MaintenancePolicy,
        SecurityDepositTerms = dto.SecurityDepositTerms,
        SecurityDeposit = dto.SecurityDeposit,
        AdminFee = dto.AdminFee,
        Currency = dto.Currency ?? "KES",
        // MpesaPaybill/MpesaTill/MpesaAccountNumber are deliberately NOT mapped from the
        // request here - they're superseded by the platform-wide paybill + the listing's
        // own ListingCode (see ToDto's computed platformPaybill/listingAccountReference),
        // and an owner-supplied value for these would be misleading since it's never
        // actually used for real payment routing.
        BankName = dto.BankName,
        BankAccountName = dto.BankAccountName,
        BankAccountNumber = dto.BankAccountNumber,
        BankBranch = dto.BankBranch,
        PaymentInstructions = dto.PaymentInstructions,
        OnboardingInstructions = dto.OnboardingInstructions,
        AccessInstructions = dto.AccessInstructions,
        ItemsToCarry = dto.ItemsToCarry,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    private static void ApplyUpdate(UpsertTermsRequest dto, PropertyTerms terms)
    {
        terms.Title = dto.Title ?? terms.Title;
        terms.TermsContent = dto.TermsContent ?? terms.TermsContent;
        terms.HouseRules = dto.HouseRules ?? terms.HouseRules;
        terms.PaymentTerms = dto.PaymentTerms ?? terms.PaymentTerms;
        terms.NoticePeriod = dto.NoticePeriod ?? terms.NoticePeriod;
        terms.PetPolicy = dto.PetPolicy ?? terms.PetPolicy;
        terms.MaintenancePolicy = dto.MaintenancePolicy ?? terms.MaintenancePolicy;
        terms.SecurityDepositTerms = dto.SecurityDepositTerms ?? terms.SecurityDepositTerms;
        terms.SecurityDeposit = dto.SecurityDeposit ?? terms.SecurityDeposit;
        terms.AdminFee = dto.AdminFee ?? terms.AdminFee;
        terms.Currency = dto.Currency ?? terms.Currency;
        // See MapToEntity's identical note - these three are no longer owner-writable.
        terms.BankName = dto.BankName ?? terms.BankName;
        terms.BankAccountName = dto.BankAccountName ?? terms.BankAccountName;
        terms.BankAccountNumber = dto.BankAccountNumber ?? terms.BankAccountNumber;
        terms.BankBranch = dto.BankBranch ?? terms.BankBranch;
        terms.PaymentInstructions = dto.PaymentInstructions ?? terms.PaymentInstructions;
        terms.OnboardingInstructions = dto.OnboardingInstructions ?? terms.OnboardingInstructions;
        terms.AccessInstructions = dto.AccessInstructions ?? terms.AccessInstructions;
        terms.ItemsToCarry = dto.ItemsToCarry ?? terms.ItemsToCarry;
        terms.UpdatedAt = DateTime.UtcNow;
    }

    // NOTE: must assign explicit camelCase names here, NOT the `new { t.Prop }` member-projection
    // shorthand - that shorthand preserves the entity's own PascalCase property name verbatim, and
    // this Functions host's WriteAsJsonAsync has no camelCase naming policy configured, so a
    // shorthand-projected DTO serializes as PascalCase on the wire (e.g. "SecurityDeposit" instead
    // of "securityDeposit"). The frontend's PropertyTerms type only reads camelCase fields, so
    // every field here was silently arriving as undefined - confirmed live: GET
    // listings/{id}/terms was returning real data (TermsContent, SecurityDeposit, etc. all
    // populated), yet the Review & Accept Terms screen rendered nothing at all.
    //
    // platformPaybill/listingAccountReference are computed, not persisted - they replace
    // mpesaPaybill/mpesaAccountNumber as the values actually shown to an owner/tenant, since
    // those two are the ones genuinely wired into real payment routing (see
    // StkPushFunctions/C2bFunctions). The raw legacy mpesa* fields are still included as-is
    // for any older stored data, but are no longer owner-editable (see MapToEntity/ApplyUpdate).
    private async Task<object> ToDtoAsync(PropertyTerms t)
    {
        var listingCode = await _db.Listings
            .Where(l => l.Id == t.ListingId)
            .Select(l => l.ListingCode)
            .FirstOrDefaultAsync();
        var platformPaybill = _configuration["Mpesa:ShortCode"] ?? "174379";

        return new
        {
            id = t.Id, listingId = t.ListingId, title = t.Title, termsContent = t.TermsContent,
            houseRules = t.HouseRules, paymentTerms = t.PaymentTerms, noticePeriod = t.NoticePeriod,
            petPolicy = t.PetPolicy, maintenancePolicy = t.MaintenancePolicy,
            securityDepositTerms = t.SecurityDepositTerms, securityDeposit = t.SecurityDeposit,
            adminFee = t.AdminFee, currency = t.Currency,
            mpesaPaybill = t.MpesaPaybill, mpesaTill = t.MpesaTill, mpesaAccountNumber = t.MpesaAccountNumber,
            platformPaybill, listingAccountReference = listingCode,
            bankName = t.BankName, bankAccountName = t.BankAccountName, bankAccountNumber = t.BankAccountNumber,
            bankBranch = t.BankBranch,
            paymentInstructions = t.PaymentInstructions, onboardingInstructions = t.OnboardingInstructions,
            accessInstructions = t.AccessInstructions, itemsToCarry = t.ItemsToCarry,
            isActive = t.IsActive, createdAt = t.CreatedAt, updatedAt = t.UpdatedAt
        };
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode code, object data)
    {
        var res = req.CreateResponse(code);
        await res.WriteAsJsonAsync(data);
        return res;
    }

    private static async Task<HttpResponseData> Error(HttpRequestData req, HttpStatusCode code, string msg)
    {
        var res = req.CreateResponse(code);
        await res.WriteAsJsonAsync(new { error = msg });
        return res;
    }
}

// ── Request DTO ───────────────────────────────────────────────────────────────
public record UpsertTermsRequest(
    string? Title,
    string? TermsContent,
    string? HouseRules,
    string? PaymentTerms,
    string? NoticePeriod,
    string? PetPolicy,
    string? MaintenancePolicy,
    string? SecurityDepositTerms,
    decimal? SecurityDeposit,
    decimal? AdminFee,
    string? Currency,
    string? MpesaPaybill,
    string? MpesaTill,
    string? MpesaAccountNumber,
    string? BankName,
    string? BankAccountName,
    string? BankAccountNumber,
    string? BankBranch,
    string? PaymentInstructions,
    string? OnboardingInstructions,
    string? AccessInstructions,
    string? ItemsToCarry);
