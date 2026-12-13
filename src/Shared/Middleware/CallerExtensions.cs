using System.Security.Claims;
using Microsoft.Azure.Functions.Worker;

namespace StayHere.Shared.Middleware;

public static class CallerExtensions
{
    /// <summary>Identity set by AuthenticationMiddleware (real JWT, or the SKIP_AUTH dev principal).
    /// UserId is null for anonymous callers.</summary>
    public static (Guid? UserId, bool IsAdmin) GetCaller(this FunctionContext context)
    {
        if (!context.Items.TryGetValue("User", out var value) || value is not ClaimsPrincipal principal)
            return (null, false);

        var id = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return (Guid.TryParse(id, out var userId) ? userId : null, principal.IsInRole("Admin"));
    }
}
