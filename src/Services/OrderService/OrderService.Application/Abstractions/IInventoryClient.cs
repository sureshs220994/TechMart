using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Application.Abstractions
{
    public record ProductInfo(Guid ProductId, string Name, decimal Price, int AvailableStock);

    public interface IInventoryClient
    {
        Task<IReadOnlyList<ProductInfo>> GetProductsAsync(
            IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);
    }

}
