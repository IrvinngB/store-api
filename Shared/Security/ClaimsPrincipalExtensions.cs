using System.Security.Claims;
using StoreApi.Modules.Identity;

namespace StoreApi.Shared.Security;

public static class ClaimsPrincipalExtensions
{
    public static int CurrentUserId(this ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirst("sub")?.Value ?? throw new InvalidOperationException("Missing sub claim."));

    public static string CurrentUserName(this ClaimsPrincipal principal) =>
        principal.FindFirst("name")?.Value ?? "Repartidor";

    public static bool IsStaff(this ClaimsPrincipal principal) =>
        Roles.Staff.Any(principal.IsInRole);

    public static bool IsDelivery(this ClaimsPrincipal principal) =>
        Roles.Delivery.Any(principal.IsInRole);

    // null means "all orders" (staff/admin); otherwise the caller's own id.
    public static int? OrderScope(this ClaimsPrincipal principal) =>
        principal.IsStaff() ? null : principal.CurrentUserId();
}
