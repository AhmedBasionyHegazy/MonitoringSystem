using Microsoft.AspNetCore.Mvc;
using MonitoringSystem.Infrastructure.Persistence;
using MonitoringSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(ApplicationDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.UserName == request.Username);

        if (user == null)
            return Unauthorized("Invalid credentials");

        var hashedPassword = HashPassword(request.Password);

        if (user.PasswordHash != hashedPassword)
            return Unauthorized("Invalid credentials");

        var token = _jwtService.GenerateToken(user.UserName);

        return Ok(new { token });
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}

public record LoginRequest(string Username, string Password);
