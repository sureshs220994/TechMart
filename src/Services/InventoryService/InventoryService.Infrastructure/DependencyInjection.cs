using InventoryService.Application.Abstractions;
using InventoryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<InventoryDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("InventoryDb")));
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
