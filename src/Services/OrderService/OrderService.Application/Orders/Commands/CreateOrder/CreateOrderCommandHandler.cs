using FluentValidation.Results;
using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Application.Common.Exceptions;
using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _orders;
        private readonly IInventoryClient _inventory;
        public CreateOrderCommandHandler(IOrderRepository orders, IInventoryClient inventory)
        {
            _orders = orders;
            _inventory = inventory;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // 1. Combine duplicate lines: product -> total quantity
            var requested = request.Items
                .GroupBy(i => i.ProductId)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

            // 2. One batch call to Inventory for the real names, prices and stock
            var products = await _inventory.GetProductsAsync(requested.Keys.ToList(), cancellationToken);
            var byId = products.ToDictionary(p => p.ProductId);

            // 3. Unknown products -> 400
            var missing = requested.Keys.Where(id => !byId.ContainsKey(id)).ToList();
            if (missing.Count > 0)
            {
                var failures = missing.Select(id =>
                    new ValidationFailure("Items", $"Product '{id}' does not exist."));
                throw new ValidationException(failures.ToString());
            }

            // 4. Not enough stock -> 409
            var shortages = requested
                .Where(r => byId[r.Key].AvailableStock < r.Value)
                .Select(r => $"'{byId[r.Key].Name}' (requested {r.Value}, available {byId[r.Key].AvailableStock})")
                .ToList();

            if (shortages.Count > 0)
                throw new ConflictException("Insufficient stock for: " + string.Join(", ", shortages));

            // 5. Build the aggregate with the TRUE name and price from Inventory
            var order = new Order(request.CustomerId);

            foreach (var (productId, quantity) in requested)
            {
                var product = byId[productId];
                order.AddItem(product.ProductId, product.Name, product.Price, quantity);
            }

            await _orders.AddAsync(order, cancellationToken);
            await _orders.SaveChangesAsync(cancellationToken);

            return order.Id;
        }
    }
}
