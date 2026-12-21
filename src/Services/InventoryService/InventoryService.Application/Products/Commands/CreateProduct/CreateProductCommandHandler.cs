using InventoryService.Application.Abstractions;
using InventoryService.Application.Common.Exceptions;
using InventoryService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace InventoryService.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _productRepository;
        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var sku = request.Sku.Trim().ToUpperInvariant();
            if (await _productRepository.SkuExistsAsync(sku, ct))
                throw new ConflictException($"A product with SKU '{sku}' already exists.");
            var product = new Product(request.Name, sku, request.Price, request.StockQuantity);
            await _productRepository.AddAsync(product, ct);
            await _productRepository.SaveChangesAsync(ct);
            return product.Id;
        }
    }
}
