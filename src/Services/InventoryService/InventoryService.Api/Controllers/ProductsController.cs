using InventoryService.Application.Products.Commands.CreateProduct;
using InventoryService.Application.Products.Dtos;
using InventoryService.Application.Products.Queries.GetProductById;
using InventoryService.Application.Products.Queries.GetProducts;
using InventoryService.Application.Products.Queries.GetProductsByIds;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ISender _sender;
        public ProductsController(ISender sender) => _sender = sender;

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand createProductCommand, CancellationToken ct)
        {
            var id = await _sender.Send(createProductCommand, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
        {
            var product = await _sender.Send(new GetProductByIdQuery(id), ct);
            return Ok(product);
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(GetProductsQuery getProductsQuery, CancellationToken ct)
        {
            var products = await _sender.Send(getProductsQuery, ct);
            return Ok(products);
        }
        [HttpGet("by-ids")]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetByIds([FromQuery] Guid[] ids, CancellationToken ct)
        {
            var products = await _sender.Send(new GetProductsByIdsQuery(ids), ct);
            return Ok(products);
        }
    }
}
