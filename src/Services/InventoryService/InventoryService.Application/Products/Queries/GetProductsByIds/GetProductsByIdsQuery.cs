using InventoryService.Application.Products.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Application.Products.Queries.GetProductsByIds
{
    public record GetProductsByIdsQuery(IReadOnlyCollection<Guid> Ids) : IRequest<List<ProductDto>>;
}
