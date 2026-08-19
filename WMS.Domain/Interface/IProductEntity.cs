using WMS.Domain.Entity;
using WMS.Domain.Enum;

namespace WMS.Domain.Interface
{
    internal interface IProductEntity
    {
        public Task<ProductEntity?> GetProductByIdAsync(Guid id);
        public Task<ProductEntity> GetProductByName(string name);
    }
}
