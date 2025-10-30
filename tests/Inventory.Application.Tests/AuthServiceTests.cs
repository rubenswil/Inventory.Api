using Inventory.Application.Services;
using Inventory.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Inventory.Application.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task Login_ReturnsToken_ForSeededAdmin()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(System.Guid.NewGuid().ToString()).Options;
        using var db = new InventoryDbContext(options);

        // Ensure DB is created (and any seeding in OnModelCreating runs)
        await db.Database.EnsureCreatedAsync();

        var inMemorySettings = new Dictionary<string, string> {
            {"Jwt:Key","ToTestSecreKey_ChangeThisToASecureRandomStringOfAtLeast32Bytes "},
            {"Jwt:Issuer","Test"},
            {"Jwt:Audience","Test"}
        };
        var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        var svc = new AuthService(db, config);
        var token = await svc.LoginAsync(new Inventory.Application.DTOs.LoginRequest{ Username = "admin", Password = "admin123" });
        Assert.False(string.IsNullOrEmpty(token));
    }
}