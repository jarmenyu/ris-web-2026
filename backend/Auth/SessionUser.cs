using System.Security.Claims;
using LiftService.Api.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LiftService.Api.Auth;

public static class Roles
{
    public const string Watchman = "Watchman";
    public const string Master = "Master";
    public const string Mechanic = "Mechanic";
}

public sealed record SessionUser(int Id, string Login, string FullName, string Role, int? BuildingId)
{
    public static SessionUser From(User user) =>
        new(user.Id, user.Login, user.FullName, user.Role, user.BuildingId);

    public static SessionUser From(ClaimsPrincipal principal) => new(
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!),
        principal.FindFirstValue(ClaimTypes.Name)!,
        principal.FindFirstValue("full_name")!,
        principal.FindFirstValue(ClaimTypes.Role)!,
        int.TryParse(principal.FindFirstValue("building_id"), out var buildingId) ? buildingId : null);

    public ClaimsPrincipal Principal()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, Id.ToString()),
            new(ClaimTypes.Name, Login),
            new("full_name", FullName),
            new(ClaimTypes.Role, Role)
        };
        if (BuildingId is int buildingId)
            claims.Add(new Claim("building_id", buildingId.ToString()));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }
}
