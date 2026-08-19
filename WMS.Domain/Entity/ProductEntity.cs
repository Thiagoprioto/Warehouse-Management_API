using System;
using System.Collections.Generic;
using System.Text;
using WMS.Domain.Enum;
using WMS.Domain.Exceptions;
using WMS.Domain.Interface;

namespace WMS.Domain.Entity
{
    public class ProductEntity 
    {
        public Guid Id { get; private set; }
        public string Sku { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public decimal UnitPrice { get; private set; }
        public int MinimumStock { get; private set; }
        public ProductOnSaleEnum ProductOnSaleEnum { get; private set; }

        protected ProductEntity() { }

        public ProductEntity(string sku, string name, int minimumStock, decimal unitPrice)
        {
            Sku = ValidateSku(sku);
            Name = name;
            MinimumStock = minimumStock;
            UnitPrice = unitPrice;
            ProductOnSaleEnum = ProductOnSaleEnum.OnSale;
        }

        private static string ValidateSku(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                throw new DomainException("The product SKU is required.");

            var skuFormatado = sku.Trim().ToUpperInvariant();

            if (skuFormatado.Length is < 3 or > 50)
                throw new DomainException("The SKU must have between 3 and 50 characters.");

            // Opcional: regex para permitir apenas letras, números e hífens
            if (!System.Text.RegularExpressions.Regex.IsMatch(skuFormatado, @"^[A-Z0-9\-]+$"))
                throw new DomainException("The SKU must contain only letters, numbers, and hyphens.");

            return skuFormatado;
        }

        public void UpdateProduct(string name, decimal unitPrice, int minimumStock, ProductOnSaleEnum productOnSaleEnum)
        {
            var validationMessage = ValidadeDomain(name, unitPrice, minimumStock, productOnSaleEnum);
            if (!string.IsNullOrEmpty(validationMessage))
                throw new DomainException(validationMessage);
            Name = name;
            UnitPrice = unitPrice;
            MinimumStock = minimumStock;
            ProductOnSaleEnum = productOnSaleEnum;
        }

        public string ValidadeDomain(string name, decimal unitPrice, int minimumStock, ProductOnSaleEnum productOnSaleEnum)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Product name cannot be empty.";

            if (unitPrice <= 0)
                return "Unit price must be greater than zero.";

            if (minimumStock < 0)
                return "Minimum stock cannot be negative.";

            if (productOnSaleEnum == ProductOnSaleEnum.Discontinued && minimumStock > 0)
                return "Discontinued products cannot have a minimum stock greater than zero.";
            return string.Empty;
        }
    }
}
