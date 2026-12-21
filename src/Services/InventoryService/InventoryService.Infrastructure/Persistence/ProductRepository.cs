using InventoryService.Application.Abstractions;
using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Infrastructure.Persistence
{
    public class ProductRepository : IProductRepository
    {
        private readonly InventoryDbContext _dbContext;
        public ProductRepository(InventoryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(Product product, CancellationToken ct = default)
        {
            await _dbContext.Products.AddAsync(product, ct);
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        => await _dbContext.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);


        public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            return await _dbContext.Products.AsNoTracking().Where(x => ids.ToList().Contains(x.Id)).ToListAsync(ct);
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _dbContext.SaveChangesAsync(ct);

        public Task<bool> SkuExistsAsync(string sku, CancellationToken ct = default)
        => _dbContext.Products.AnyAsync(p => p.Sku == sku, ct);
    }
}
