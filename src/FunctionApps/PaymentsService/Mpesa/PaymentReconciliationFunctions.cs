using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StayHere.Infrastructure.Persistence;
using StayHere.Shared.Attributes;

namespace StayHere.PaymentsService.Mpesa;

/// <summary>
/// Read-only payment reconciliation endpoints. These exist purely so Admins (and, scoped to
/// their own payments, PropertyOwners) can SEE how RentalPayments routed - which listing/owner
/// a payment resolved to, and whether it's still unmatched - without yet offering any
/// edit/action capability (see PaymentQueryFunctions for the existing manual-confirm/match
/// mutations, which this file deliberately does not duplicate or replace).
///
/// GET payments/admin                    Paginated, filterable list of all payments [Admin]
/// GET payments/owner/{ownerId}          Paginated list scoped to one owner's payments [PropertyOwner, Admin]
/// </summary>
public class PaymentReconciliationFunctions
{
    private readonly StayHereDbContext _db;
    private readonly ILogger<PaymentReconciliationFunctions> _log;

    public PaymentReconciliationFunctions(StayHereDbContext db, ILogger<PaymentReconciliationFunctions> log)
    {
        _db = db;
        _log = log;
    }

    // ── Admin: all payments, filterable ────────────────────────────────────────

    /// <summary>
    /// GET payments/admin?status=&amp;source=&amp;ownerId=&amp;listingCode=&amp;page=&amp;pageSize=
    ///
    /// Flat, newest-first (by InitiatedAt) list of every RentalPayment row, with the denormalized
    /// routing fields (ListingId/ListingCode/OwnerId/AccountReferenceSent) populated by
    /// StkPushFunctions/C2bFunctions at confirmation/match time. `isUnmatched` is computed here
    /// (ApplicationId AND ShortStayBookingId both null) rather than stored, so it always reflects
    /// the live relationship instead of a snapshot that could drift if a payment is later matched.
    /// </summary>
    [Function("GetAdminPayments")]
    [Authorize("Admin")]
    public async Task<HttpResponseData> GetAdminPayments(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "payments/admin")] HttpRequestData req)
    {
        var q = System.Web.HttpUtility.ParseQueryString(req.Url.Query ?? "");
        var status = q["status"];
        var source = q["source"];
        var listingCode = q["listingCode"];
        Guid? ownerId = Guid.TryParse(q["ownerId"], out var oid) ? oid : null;
        var (page, pageSize) = ParsePageQuery(q);

        var query = _db.RentalPayments.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.Status != null && p.Status.ToLower() == status.ToLower());
        if (!string.IsNullOrWhiteSpace(source))
            query = query.Where(p => p.TransactionSource != null && p.TransactionSource.ToLower() == source.ToLower());
        if (!string.IsNullOrWhiteSpace(listingCode))
            query = query.Where(p => p.ListingCode != null && p.ListingCode.ToLower() == listingCode.ToLower());
        if (ownerId.HasValue)
            query = query.Where(p => p.OwnerId == ownerId.Value);

        var totalCount = await query.CountAsync();

        var joined = query
            .OrderByDescending(p => p.InitiatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .GroupJoin(_db.PropertyOwners, p => p.OwnerId, o => (Guid?)o.Id, (p, owners) => new { p, owners })
            .SelectMany(x => x.owners.DefaultIfEmpty(), (x, owner) => new { x.p, owner });

        // NOTE: explicit camelCase property assignment below, not `new { p.Prop }` shorthand -
        // this Functions host has no camelCase naming policy configured on WriteAsJsonAsync, so a
        // shorthand projection would leak PascalCase onto the wire and the admin portal table
        // (which only reads camelCase) would silently render blanks. See StkPushFunctions /
        // PropertyTermsFunctions for the same note on this exact, previously-confirmed bug.
        var rows = await joined
            .Select(x => new
            {
                id = x.p.Id,
                listingCode = x.p.ListingCode,
                ownerId = x.p.OwnerId,
                ownerName = x.owner != null ? x.owner.FullName : null,
                applicationId = x.p.ApplicationId,
                shortStayBookingId = x.p.ShortStayBookingId,
                paymentType = x.p.PaymentType,
                amount = x.p.Amount,
                currency = x.p.Currency,
                method = x.p.Method,
                status = x.p.Status,
                transactionSource = x.p.TransactionSource,
                billRefNumber = x.p.BillRefNumber,
                accountReferenceSent = x.p.AccountReferenceSent,
                mpesaReceiptNumber = x.p.MpesaReceiptNumber,
                mpesaTransactionId = x.p.MpesaTransactionId,
                initiatedAt = x.p.InitiatedAt,
                confirmedAt = x.p.ConfirmedAt,
                isUnmatched = x.p.ApplicationId == null && x.p.ShortStayBookingId == null
            })
            .ToListAsync();

        return await Json(req, HttpStatusCode.OK, new
        {
            items = rows,
            totalCount,
            page,
            pageSize,
            totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 0
        });
    }

    // ── Owner: own payments only ───────────────────────────────────────────────

    /// <summary>
    /// GET payments/owner/{ownerId}?status=&amp;page=&amp;pageSize=
    ///
    /// Same row shape as the admin endpoint (minus ownerName, which is redundant when every row
    /// already belongs to the caller). Authorization here only checks role membership
    /// ("PropertyOwner" or "Admin") via [Authorize] - it does NOT verify that the calling
    /// PropertyOwner's own id matches the {ownerId} route value. No other owner-scoped endpoint
    /// in this codebase (see PropertyOwnerFunctions.GetOwnerWallet/GetOwnerProperties/
    /// GetOwnerListings/etc. in PropertyOwnerService) does that check either - they all rely on
    /// role membership alone, and the JWT's ClaimTypes.NameIdentifier is the User.Id, not the
    /// PropertyOwner.Id, so there isn't an established claim-to-route-param comparison to copy
    /// here. Flagged explicitly: as written, any authenticated PropertyOwner can read any other
    /// owner's payments by guessing/enumerating ownerId. Matches existing codebase behavior but
    /// is a real gap worth closing (e.g. once a PropertyOwner.Id claim is added to the JWT).
    /// </summary>
    [Function("GetOwnerPayments")]
    [Authorize("PropertyOwner", "Admin")]
    public async Task<HttpResponseData> GetOwnerPayments(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "payments/owner/{ownerId:guid}")] HttpRequestData req,
        Guid ownerId)
    {
        var q = System.Web.HttpUtility.ParseQueryString(req.Url.Query ?? "");
        var status = q["status"];
        var (page, pageSize) = ParsePageQuery(q);

        var query = _db.RentalPayments.AsNoTracking()
            .Where(p => p.OwnerId == ownerId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.Status != null && p.Status.ToLower() == status.ToLower());

        var totalCount = await query.CountAsync();

        var rows = await query
            .OrderByDescending(p => p.InitiatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                id = p.Id,
                listingCode = p.ListingCode,
                applicationId = p.ApplicationId,
                shortStayBookingId = p.ShortStayBookingId,
                paymentType = p.PaymentType,
                amount = p.Amount,
                currency = p.Currency,
                method = p.Method,
                status = p.Status,
                transactionSource = p.TransactionSource,
                billRefNumber = p.BillRefNumber,
                accountReferenceSent = p.AccountReferenceSent,
                mpesaReceiptNumber = p.MpesaReceiptNumber,
                mpesaTransactionId = p.MpesaTransactionId,
                initiatedAt = p.InitiatedAt,
                confirmedAt = p.ConfirmedAt,
                isUnmatched = p.ApplicationId == null && p.ShortStayBookingId == null
            })
            .ToListAsync();

        return await Json(req, HttpStatusCode.OK, new
        {
            items = rows,
            totalCount,
            page,
            pageSize,
            totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 0
        });
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static (int page, int pageSize) ParsePageQuery(System.Collections.Specialized.NameValueCollection q)
    {
        int page = 1, pageSize = 20;
        if (int.TryParse(q["page"], out var p) && p > 0) page = p;
        if (int.TryParse(q["pageSize"], out var ps) && ps > 0) pageSize = Math.Min(ps, 200);
        return (page, pageSize);
    }

    private static async Task<HttpResponseData> Json(HttpRequestData req, HttpStatusCode code, object data)
    {
        var res = req.CreateResponse(code);
        await res.WriteAsJsonAsync(data);
        return res;
    }
}
