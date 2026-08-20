using WMS.Domain.Entity;

namespace WMS.Domain.Repository
{
    public interface IProductRepository
    {
        Task<ProductEntity?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ProductEntity>> GetProductByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<ProductEntity?> GetProductBySkuAsync(string sku, CancellationToken cancellationToken = default);
        Task<ProductEntity> AddProductAsync(ProductEntity product, CancellationToken cancellationToken = default);
        Task<ProductEntity> UpdateProductAsync(ProductEntity product, CancellationToken cancellationToken = default);

    }
}