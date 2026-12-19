using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartClinic.Api.Data;
using SmartClinic.Shared.DTOs;
using SmartClinic.Shared.Models;

namespace SmartClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == email))
            return BadRequest(new { message = "An account with this email already exists." });

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Patient"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(BuildAuthResponse(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        if (user == null)
            return Unauthorized(new { message = "Invalid email or password." });

        bool valid;
        if (user.PasswordHash.StartsWith("$2"))
        {
            valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        }
        else
        {
            // Fallback for legacy plaintext seeded passwords, auto-upgrade to BCrypt
            valid = user.PasswordHash == dto.Password;
            if (valid)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                await _db.SaveChangesAsync();
            }
        }

        if (!valid)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(BuildAuthResponse(user));
    }

    [HttpPost("seed-passwords")]
    public async Task<ActionResult> SeedDefaultPasswords()
    {
        var users = await _db.Users.ToListAsync();
        int updated = 0;

        foreach (var u in users)
        {
            if (!u.PasswordHash.StartsWith("$2"))
            {
                var defaultPass = u.Role == "Doctor" ? "Doctor123!" : "Patient123!";
                u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(defaultPass);
                updated++;
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = $"Updated {updated} user(s) with BCrypt password hashes." });
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = jwtSection["Key"] ?? "SmartClinic-V2-Super-Secret-Key-2026-Change-Me!";
        var issuer = jwtSection["Issuer"] ?? "SmartClinic.Api";
        var audience = jwtSection["Audience"] ?? "SmartClinic.Web";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: credentials
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
}
