using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using OrderService.Application.Abstractions;
using OrderService.Application.Common.Exceptions;
using System.Net.Http;
using System.Net.Http.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.WebRequestMethods;

namespace OrderService.Infrastructure.Clients
{
    public class InventoryHttpClient : IInventoryClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<InventoryHttpClient> _logger;
        public InventoryHttpClient(HttpClient httpClient, ILogger<InventoryHttpClient> logger) { _httpClient = httpClient; _logger = logger; }
        public async Task<IReadOnlyList<ProductInfo>> GetProductsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken ct = default)
        {
            if (productIds.Count == 0)
                return Array.Empty<ProductInfo>();
            var query = string.Join("&", productIds.Select(id => $"ids={id}"));

            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<InventoryProductResponse>>(
                    $"api/products/by-ids?{query}", ct);

                return (response ?? new List<InventoryProductResponse>())
                    .Select(p => new ProductInfo(p.Id, p.Name, p.Price, p.StockQuantity))
                    .ToList();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Inventory service call failed");
                throw new ExternalServiceUnavailableException("Inventory", ex);
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "Inventory service call timed out");
                throw new ExternalServiceUnavailableException("Inventory", ex);
            }
        }
    }
    
    internal sealed record InventoryProductResponse(
        Guid Id, string Name, string Sku, decimal Price, int StockQuantity);
}
