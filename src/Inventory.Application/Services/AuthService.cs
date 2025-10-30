using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Inventory.Application.Services;

public class AuthService : IAuthService
{
    private readonly InventoryDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(InventoryDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;

        // seed admin if none exists
        if (!_db.Users.Any())
        {
			var hashed = BCrypt.Net.BCrypt.HashPassword("admin123");
			_db.Users.Add(new User { Username = "admin", PasswordHash = hashed, Role = "Admin" });
            _db.SaveChanges();
		}
    }

    public Task<string?> LoginAsync(LoginRequest req)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == req.Username);
		if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash)) Task.FromResult<string?>(null);		

        var jwt = _config.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwt["Key"]!);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddHours(3),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = jwt["Issuer"],
            Audience = jwt["Audience"]
        });
        return Task.FromResult(handler.WriteToken(token));
    }
}