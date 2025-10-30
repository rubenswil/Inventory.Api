using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly InventoryDbContext _db;
    public InventoryService(InventoryDbContext db) => _db = db;

    public async Task AdjustStockAsync(Guid productId, Guid warehouseId, int delta)
    {
        var item = await _db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == warehouseId);
        if (item == null)
        {
            if (delta < 0) throw new InvalidOperationException("No stock to remove.");
            item = new InventoryItem { ProductId = productId, WarehouseId = warehouseId, Quantity = delta, LastUpdated = DateTime.UtcNow };
            await _db.InventoryItems.AddAsync(item);
        }
        else
        {
            var newQty = item.Quantity + delta;
            if (newQty < 0) throw new InvalidOperationException("Insufficient stock.");
            item.Quantity = newQty;
            item.LastUpdated = DateTime.UtcNow;
            _db.InventoryItems.Update(item);
        }
        await _db.SaveChangesAsync();
    }
}