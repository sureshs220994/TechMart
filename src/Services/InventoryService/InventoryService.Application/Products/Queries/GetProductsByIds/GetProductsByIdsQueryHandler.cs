using InventoryService.Application.Abstractions;
using InventoryService.Application.Products.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Application.Products.Queries.GetProductsByIds
{
    public class GetProductsByIdsQueryHandler : IRequestHandler<GetProductsByIdsQuery, IReadOnlyList<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        public GetProductsByIdsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsByIdsQuery request, CancellationToken ct)
        {
            var products = await _productRepository.GetByIdsAsync(request.Ids, ct);
            return products.Select(p => p.ToDto()).ToList();
        }
    }
}
