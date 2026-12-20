using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Application.Common.Exceptions;
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler: IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _orders;

        public GetOrderByIdQueryHandler(IOrderRepository orders) { _orders = orders; }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
        {
            var order = await _orders.GetByIdAsync(request.Id, ct)
                            ?? throw new NotFoundException(nameof(Order), request.Id);
            return order.ToDto();
        }
    }
}
