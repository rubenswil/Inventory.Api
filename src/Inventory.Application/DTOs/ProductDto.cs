using System;

namespace Inventory.Application.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal UnitPrice { get; set; }
}