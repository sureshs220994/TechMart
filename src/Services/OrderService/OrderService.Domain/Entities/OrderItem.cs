using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderService.Domain.Exceptions;

namespace OrderService.Domain.Entities;

public class OrderItem
{
    private OrderItem() { }   // for EF Core

    internal OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        if (productId == Guid.Empty) throw new DomainException("Product id is required.");
        if (string.IsNullOrWhiteSpace(productName)) throw new DomainException("Product name is required.");
        if (unitPrice <= 0) throw new DomainException("Unit price must be greater than zero.");
        if (quantity <= 0) throw new DomainException("Quantity must be greater than zero.");

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    internal void IncreaseQuantity(int quantity) => Quantity += quantity;
}