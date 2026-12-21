using InventoryService.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace InventoryService.Domain.Entities
{
    public class Product
    {
        private Product() { }

        public Product(string name, string sku, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Product name is required.");
            if (string.IsNullOrWhiteSpace(sku)) throw new DomainException("SKU is required.");
            if (price <= 0) throw new DomainException("Price must be greater than zero.");
            if (stockQuantity < 0) throw new DomainException("Stock quantity cannot be negative.");

            Id = Guid.NewGuid();
            Name = name.Trim();
            Sku = sku.Trim().ToUpperInvariant();
            Price = price;
            StockQuantity = stockQuantity;
            CreatedAtUtc = DateTime.UtcNow;
        }
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Sku { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        public bool HasStock(int quantity) => quantity > 0 && StockQuantity >= quantity;

        public void Reserve(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity to reserve must be greater than zero.");
            if (StockQuantity < quantity)
                throw new DomainException(
                    $"Insufficient stock for '{Name}'. Requested {quantity}, available {StockQuantity}.");

            StockQuantity -= quantity;
        }

        public void Release(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity to release must be greater than zero.");

            StockQuantity += quantity;
        }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0) throw new DomainException("Price must be greater than zero.");
            Price = newPrice;
        }
    }
}

