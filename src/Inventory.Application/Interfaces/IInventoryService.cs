using System.Threading.Tasks;

namespace Inventory.Application.Interfaces;

public interface IInventoryService
{
    Task AdjustStockAsync(Guid productId, Guid warehouseId, int delta);
}