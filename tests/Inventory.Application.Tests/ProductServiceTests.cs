using Inventory.Application.DTOs;
using Inventory.Application.Services;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Inventory.Application.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_SetsDtoId_AndCallsRepository()
    {
        var repoMock = new Mock<IProductRepository>();
        Product? captured = null;
        repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
                .Returns(Task.CompletedTask)
                .Callback<Product>(p => captured = p);
        repoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var svc = new ProductService(repoMock.Object);
        var dto = new ProductDto { SKU = "SKU1", Name = "Prod", UnitPrice = 9.99m };

        var result = await svc.CreateAsync(dto);

        Assert.NotEqual(default, result.Id);
        Assert.NotNull(captured);
        Assert.Equal(captured!.Id, result.Id);
        repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);1, 
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProduct_WhenExists()
    {
        var repoMock = new Mock<IProductRepository>();

        var existing = new Product
        {
            Id = Guid.NewGuid(),
            SKU = "OLD-SKU",
            Name = "Old Name",
            UnitPrice = 1.23m
        };

        repoMock.Setup(r => r.GetByIdAsync(existing.Id)).ReturnsAsync(existing);

        Product? updatedArg = null;
        repoMock.Setup(r => r.UpdateAsync(It.IsAny<Product>()))
                .Returns(Task.CompletedTask)
                .Callback<Product>(p => updatedArg = p);
        repoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var svc = new ProductService(repoMock.Object);

        var dto = new ProductDto
        {
            Id = existing.Id,
            SKU = "NEW-SKU",
            Name = "New Name",
            UnitPrice = 9.99m
        };

        await svc.UpdateAsync(dto);

        // The repository returned instance should have been mutated by the service
        Assert.Equal("NEW-SKU", existing.SKU);
        Assert.Equal("New Name", existing.Name);
        Assert.Equal(9.99m, existing.UnitPrice);

        // The same instance should be passed to UpdateAsync
        Assert.Same(existing, updatedArg);

        repoMock.Verify(r => r.GetByIdAsync(existing.Id), Times.Once);
        repoMock.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Once);
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsKeyNotFound_WhenProductDoesNotExist()
    {
        var repoMock = new Mock<IProductRepository>();

        var dto = new ProductDto
        {
            Id = Guid.NewGuid(),
            SKU = "SKU",
            Name = "Name",
            UnitPrice = 1m
        };

        repoMock.Setup(r => r.GetByIdAsync(dto.Id)).ReturnsAsync((Product?)null);

        var svc = new ProductService(repoMock.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.UpdateAsync(dto));

        repoMock.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_CallsRepositoryDelete_WhenCalled()
    {
        var repoMock = new Mock<IProductRepository>();
        var id = Guid.NewGuid();

        repoMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);

        var svc = new ProductService(repoMock.Object);

        await svc.DeleteAsync(id);

        repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        // Current service implementation forwards to repository but does not call SaveChangesAsync
        repoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}