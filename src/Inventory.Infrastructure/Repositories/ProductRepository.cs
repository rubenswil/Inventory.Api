using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly InventoryDbContext _db;
    public ProductRepository(InventoryDbContext db) => _db = db;

    public Task<Product?> GetByIdAsync(Guid id) => _db.Products.Include(p => p.InventoryItems).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Product>> GetAllAsync() => await _db.Products.AsNoTracking().ToListAsync();

    public async Task AddAsync(Product product) => await _db.Products.AddAsync(product);

    public Task UpdateAsync(Product product)
    {
        _db.Products.Update(product);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p != null) _db.Products.Remove(p);
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}