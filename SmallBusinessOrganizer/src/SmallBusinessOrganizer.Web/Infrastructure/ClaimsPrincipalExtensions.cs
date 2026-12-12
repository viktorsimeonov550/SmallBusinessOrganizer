using System.Security.Claims;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Web.Infrastructure;

/// <summary>Name and role of the signed in user, shown in the top bar.</summary>
public static class ClaimsPrincipalExtensions
{
    public static string DisplayName(this ClaimsPrincipal u) => u.FindFirstValue("FullName") ?? u.Identity?.Name ?? string.Empty;

    // The same rule as the CatalogEdit policy, used by the views to hide buttons the user cannot use.
    public static bool CanEditCatalog(this ClaimsPrincipal u) => u.IsInRole(Roles.Admin) || u.IsInRole(Roles.Manager);

    public static string RoleName(this ClaimsPrincipal u)
        => Roles.All.FirstOrDefault(u.IsInRole) is { } role ? Roles.DisplayName(role) : "Потребител";
}
