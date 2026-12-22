using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Abstractions;
using OrderService.Infrastructure.Clients;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("OrderDb")));

        services.AddScoped<IOrderRepository, OrderRepository>();
        

        services.AddHttpClient<IInventoryClient, InventoryHttpClient>(client =>
        {
            var baseUrl = config["Services:Inventory:BaseUrl"]?? throw new InvalidOperationException("Inventory service base URL is not configured.");

            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(5);
        });
        return services;
    }
}
