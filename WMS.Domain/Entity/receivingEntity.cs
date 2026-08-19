using System;
using System.Collections.Generic;
using System.Text;
using WMS.Domain.Enum;

namespace WMS.Domain.Entity
{
    public class receivingEntity
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; } = Guid.Empty;
        public Guid WarehouseId { get; private set; } = Guid.Empty;
        public ReceivingEnum ReceivingType { get; private set; }
        public int ProductQuantity { get; private set; }
        public string? Reason { get; private set; }
        public DateTime ActivityLog { get; private set; }
    }
}
