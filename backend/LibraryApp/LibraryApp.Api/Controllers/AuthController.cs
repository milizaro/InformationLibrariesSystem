using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibrariesSystem.Api.Data;
using LibrariesSystem.Api.DTOs;
using LibrariesSystem.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LibrariesSystem.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(LibrariesSystemDbContext db, IConfiguration config, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var username = request.UserName.Trim();
        if (await db.Users.AnyAsync(x => x.UserName == username, cancellationToken))
            return Conflict("Користувач із таким логіном вже існує.");

        var user = new AppUser { UserName = username, Role = "User" };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(CreateToken(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var username = request.UserName.Trim();
        var user = await db.Users.SingleOrDefaultAsync(x => x.UserName == username, cancellationToken);
        if (user is null)
            return Unauthorized("Неправильний логін або пароль.");

        var verificationResult = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
            return Unauthorized("Неправильний логін або пароль.");
        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            await db.SaveChangesAsync(cancellationToken);
        }

        return Ok(CreateToken(user));
    }

    private AuthResponse CreateToken(AppUser user)
    {
        var expiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(60);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.AppUserId.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims,
            expires: expiresAtUtc.UtcDateTime, signingCredentials: credentials);
        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
