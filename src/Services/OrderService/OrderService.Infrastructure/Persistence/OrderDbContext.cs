using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence;

public class OrderDbContext : DbContext
{
    //public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    //public DbSet<Order> Orders => Set<Order>();
    //public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDbContext).Assembly);
    //}
    public OrderDbContext(DbContextOptions<OrderDbContext> options): base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
