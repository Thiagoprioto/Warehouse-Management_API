using WMS.Domain.Entity;

namespace WMS.Domain.Repository
{
    public interface IStockMovementRepository
    {
        Task AddAsync(StockMovementEntity movement, CancellationToken cancellationToken = default);
        Task<IEnumerable<StockMovementEntity>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}
