using System.ComponentModel.DataAnnotations;
using LiftService.Api.Auth;
using LiftService.Api.Data;
using LiftService.Api.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LiftService.Api.Controllers;

public sealed record LoginRequest([Required, MaxLength(128)] string Login,
    [Required, MaxLength(512)] string Password);

[ApiController]
[Route("api/auth")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> hasher) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<SessionUser>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(row => row.Login == login, cancellationToken);
        if (user?.PasswordHash is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Problem(statusCode: 401, title: "Неверный логин или пароль.");

        var session = SessionUser.From(user);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, session.Principal());
        return Ok(session);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<SessionUser> Me() => Ok(SessionUser.From(User));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}
