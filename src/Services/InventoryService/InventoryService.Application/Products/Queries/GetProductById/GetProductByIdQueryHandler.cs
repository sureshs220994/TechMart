using InventoryService.Application.Abstractions;
using InventoryService.Application.Common.Exceptions;
using InventoryService.Application.Products.Dtos;
using InventoryService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Application.Products.Queries.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken ct)
        {
            var product = await _productRepository.GetByIdAsync(request.Id, ct);
            if (product == null)
                throw new NotFoundException(nameof(Product), request.Id);
            return product.ToDto();
        }
    }
}
