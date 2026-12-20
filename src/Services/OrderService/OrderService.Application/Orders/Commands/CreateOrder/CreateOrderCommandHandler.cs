using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _order;
        public CreateOrderCommandHandler(IOrderRepository order) { _order = order;  }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
        {
            var order = new Order(request.CustomerId);
            foreach(var item in request.Items)
                order.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);

            await _order.AddAsync(order, ct);
            await _order.SaveChangesAsync(ct);
            return order.Id;
        }
    }
}
