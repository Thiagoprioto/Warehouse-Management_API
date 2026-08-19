using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Domain.Entity
{
    public class StockEntity
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public Guid WarehouseId { get; private set; } = Guid.Empty;
        public int Quantity { get; private set; }
    }
}
