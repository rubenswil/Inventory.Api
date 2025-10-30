using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Repositories;

namespace Inventory.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<ProductDto> CreateAsync(ProductDto dto)
    {
        var entity = new Product { SKU = dto.SKU, Name = dto.Name, UnitPrice = dto.UnitPrice };
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task DeleteAsync(Guid id) => await _repo.DeleteAsync(id);

    public async Task<IEnumerable<ProductDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(p => new ProductDto { Id = p.Id, SKU = p.SKU, Name = p.Name, UnitPrice = p.UnitPrice });

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return null;
        return new ProductDto { Id = p.Id, SKU = p.SKU, Name = p.Name, UnitPrice = p.UnitPrice };
    }

    public async Task UpdateAsync(ProductDto dto)
    {
        var p = await _repo.GetByIdAsync(dto.Id);
        if (p == null) throw new KeyNotFoundException();
        p.Name = dto.Name;
        p.SKU = dto.SKU;
        p.UnitPrice = dto.UnitPrice;
        await _repo.UpdateAsync(p);
        await _repo.SaveChangesAsync();
    }
}