using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OrderService.Application.Orders.Dtos;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public record OrderItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
    public record CreateOrderCommand(Guid CustomerId, List<OrderItemRequest> Items) : IRequest<Guid>;

}
