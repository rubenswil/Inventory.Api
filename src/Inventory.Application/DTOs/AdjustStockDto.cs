using System;

namespace Inventory.Application.DTOs;

public class AdjustStockDto
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public int Delta { get; set; }
}