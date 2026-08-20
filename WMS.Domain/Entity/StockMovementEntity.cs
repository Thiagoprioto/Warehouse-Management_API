using System;
using WMS.Domain.Enum;
using WMS.Domain.Exceptions;

namespace WMS.Domain.Entity;

public class StockMovementEntity
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public int Quantity { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    protected StockMovementEntity() { }

    public StockMovementEntity(
        Guid productId,
        Guid warehouseId,
        StockMovementType movementType,
        int quantity,
        string reason)
    {
        Validate(productId, warehouseId, quantity, reason);

        Id = Guid.NewGuid();
        ProductId = productId;
        WarehouseId = warehouseId;
        MovementType = movementType;
        Quantity = quantity;
        Reason = reason.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    private static void Validate(Guid productId, Guid warehouseId, int quantity, string reason)
    {
        if (productId == Guid.Empty)
            throw new DomainException("ProductId is required.");

        if (warehouseId == Guid.Empty)
            throw new DomainException("WarehouseId is required.");

        if (quantity <= 0)
            throw new DomainException("Movement quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Reason for movement is required.");

        if (reason.Trim().Length > 250)
            throw new DomainException("Reason cannot exceed 250 characters.");
    }
}