using WMS.Domain.Entity;

namespace WMS.Domain.Repository;

public interface IStockRepository
{
    Task<StockEntity?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken = default);
    Task AddAsync(StockEntity stock, CancellationToken cancellationToken = default);
    Task UpdateAsync(StockEntity stock, CancellationToken cancellationToken = default);
}
