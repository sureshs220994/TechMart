using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.CreatedAtUtc,
        order.CancellationReason,
        order.TotalAmount,
        order.Items
             .Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.LineTotal))
             .ToList());
}