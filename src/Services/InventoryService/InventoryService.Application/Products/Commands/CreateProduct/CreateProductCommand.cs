using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Application.Products.Commands.CreateProduct
{
    public record CreateProductCommand(string Name, string Sku, decimal Price, int StockQuantity) : IRequest<Guid>;
}
