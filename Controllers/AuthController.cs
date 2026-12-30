using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThesisAdvisory.Api.Data;
using ThesisAdvisory.Api.DTOs;
using ThesisAdvisory.Api.Entities;
using ThesisAdvisory.Api.Services;

namespace ThesisAdvisory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ThesisDbContext dbContext, JwtTokenService jwtService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var emailNormalized = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(u => u.Email == emailNormalized))
            return BadRequest(new { message = "Bu e-posta adresi zaten kayıtlı." });

        var role = request.Role is Roles.Advisor or Roles.Admin ? request.Role : Roles.Student;

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = emailNormalized,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var (token, expiresAt) = jwtService.GenerateToken(user);
        return Ok(new AuthResponse(token, expiresAt, user.Id, user.FullName, user.Email, user.Role));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var emailNormalized = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == emailNormalized);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "E-posta veya parola hatalı." });

        var (token, expiresAt) = jwtService.GenerateToken(user);
        return Ok(new AuthResponse(token, expiresAt, user.Id, user.FullName, user.Email, user.Role));
    }
}