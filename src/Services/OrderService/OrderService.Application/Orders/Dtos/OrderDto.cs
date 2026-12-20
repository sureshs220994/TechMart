namespace OrderService.Application.Orders.Dtos;

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    DateTime CreatedAtUtc,
    string? CancellationReason,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items);