using Inventory.Application.Services;
using Inventory.Infrastructure;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Inventory.Application.Tests;

public class InventoryServiceTests
{
    [Fact]
    public async Task AdjustStock_AddsNewItem_WhenNoneExists()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new InventoryDbContext(options);
        var svc = new InventoryService(db);
        var p = Guid.NewGuid();
        var w = Guid.NewGuid();
        await svc.AdjustStockAsync(p, w, 5);
        var item = db.InventoryItems.FirstOrDefault(i => i.ProductId == p && i.WarehouseId == w);
        Assert.NotNull(item);
        Assert.Equal(5, item!.Quantity);
    }

    [Fact]
    public async Task AdjustStock_IncrementsQuantity_WhenItemExists()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var db = new InventoryDbContext(options);

        var p = Guid.NewGuid();
        var w = Guid.NewGuid();

        // seed existing inventory item with quantity 3
        db.InventoryItems.Add(new InventoryItem
        {
            ProductId = p,
            WarehouseId = w,
            Quantity = 3
        });
        await db.SaveChangesAsync();

        var svc = new InventoryService(db);

        // adjust by +5 => expected 8
        await svc.AdjustStockAsync(p, w, 5);

        var item = db.InventoryItems.FirstOrDefault(i => i.ProductId == p && i.WarehouseId == w);
        Assert.NotNull(item);
        Assert.Equal(8, item!.Quantity);
    }
}