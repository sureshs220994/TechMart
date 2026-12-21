using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryService.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.StockQuantity).IsRequired();
            builder.Property(p => p.CreatedAtUtc).IsRequired();

            builder.HasIndex(p => p.Sku).IsUnique();

            builder.Property<byte[]>("RowVersion").IsRowVersion();

            var seededAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Laptop",
                Sku = "LAP-001",
                Price = 55000m,
                StockQuantity = 25,
                CreatedAtUtc = seededAt
            },
            new
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Wireless Mouse",
                Sku = "MOU-001",
                Price = 799.50m,
                StockQuantity = 200,
                CreatedAtUtc = seededAt
            },
            new
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Mechanical Keyboard",
                Sku = "KEY-001",
                Price = 2499m,
                StockQuantity = 60,
                CreatedAtUtc = seededAt
            },
            new
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Name = "27-inch Monitor",
                Sku = "MON-001",
                Price = 15999m,
                StockQuantity = 10,
                CreatedAtUtc = seededAt
            },
            new
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                Name = "Limited Edition Headset",
                Sku = "HDS-001",
                Price = 8999m,
                StockQuantity = 0,
                CreatedAtUtc = seededAt
            });

        }
    }
}
