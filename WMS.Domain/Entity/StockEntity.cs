using System;
using WMS.Domain.Exceptions;

namespace WMS.Domain.Entity;

public class StockEntity
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public int Quantity { get; private set; }
    public DateTime LastUpdatedAtUtc { get; private set; }

    protected StockEntity() { }

    public StockEntity(Guid productId, Guid warehouseId, int initialQuantity = 0)
    {
        if (productId == Guid.Empty)
            throw new DomainException("ProductId is required.");

        if (warehouseId == Guid.Empty)
            throw new DomainException("WarehouseId is required.");

        if (initialQuantity < 0)
            throw new DomainException("Initial stock quantity cannot be negative.");

        Id = Guid.NewGuid();
        ProductId = productId;
        WarehouseId = warehouseId;
        Quantity = initialQuantity;
        LastUpdatedAtUtc = DateTime.UtcNow;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to add must be greater than zero.");

        Quantity += quantity;
        LastUpdatedAtUtc = DateTime.UtcNow;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity to remove must be greater than zero.");

        if (Quantity - quantity < 0)
            throw new DomainException($"Insufficient stock. Current: {Quantity}, Requested: {quantity}.");

        Quantity -= quantity;
        LastUpdatedAtUtc = DateTime.UtcNow;
    }

    public void AdjustStock(int newQuantity)
    {
        if (newQuantity < 0)
            throw new DomainException("Adjusted stock quantity cannot be negative.");

        Quantity = newQuantity;
        LastUpdatedAtUtc = DateTime.UtcNow;
    }
}