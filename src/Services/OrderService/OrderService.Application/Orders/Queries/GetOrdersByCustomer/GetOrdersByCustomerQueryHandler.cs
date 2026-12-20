using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using OrderService.Application.Orders.Dtos;
using OrderService.Application.Abstractions;

namespace OrderService.Application.Orders.Queries.GetOrdersByCustomer
{

   
    public class GetOrdersByCustomerQueryHandler: IRequestHandler<GetOrdersByCustomerQuery, IReadOnlyList<OrderDto>>
    {
        private readonly IOrderRepository _orders;
        public GetOrdersByCustomerQueryHandler(IOrderRepository orders) { _orders = orders;  }
        
        public async Task<IReadOnlyList<OrderDto>> Handle(GetOrdersByCustomerQuery request, CancellationToken ct)
        {
            var orders = await _orders.GetByCustomerAsync(request.CustomerId, ct);
            return orders.Select(x => x.ToDto()).ToList();
        }
    }
}
