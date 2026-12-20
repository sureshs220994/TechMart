using Microsoft.AspNetCore.Mvc;
using MediatR;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Dtos;
using OrderService.Application.Orders.Queries.GetOrderById;
using OrderService.Application.Orders.Queries.GetOrdersByCustomer;

namespace OrderService.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly ISender _sender;
        public OrdersController(ISender sender) { _sender = sender;  }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand command, CancellationToken ct)
        {
            var id = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid Id, CancellationToken ct)
        
            => Ok(await _sender.Send(new GetOrderByIdQuery(Id), ct));

        [HttpGet("customer/{customerId:guid}")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetByCustomer(Guid CustomerId, CancellationToken ct)
            => Ok(await _sender.Send(new GetOrdersByCustomerQuery(CustomerId), ct));
    }
}
