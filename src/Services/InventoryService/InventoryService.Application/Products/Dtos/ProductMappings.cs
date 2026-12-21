using InventoryService.Application.Products.Dtos;
using InventoryService.Domain.Entities;

namespace InventoryService.Application.Products.Dtos
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Name,
        product.Sku,
        product.Price,
        product.StockQuantity);
    }
}
