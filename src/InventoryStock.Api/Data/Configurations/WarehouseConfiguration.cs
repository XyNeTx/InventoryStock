using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouse");

        builder.HasKey(w => w.WarehouseId);
        builder.HasIndex(w => w.WarehouseCode).IsUnique();

        builder.Property(w => w.WarehouseCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(w => w.WarehouseName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.WarehouseAddress)
            .IsRequired()
            .HasMaxLength(300);
    }
}
