using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Location");

        builder.HasKey(l => l.LocationId);
        builder.HasIndex(l => new { l.WarehouseId, l.LocationCode }).IsUnique();

        builder.Property(l => l.LocationCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(l => l.LocationName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.LocationType)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(l => l.Warehouse)
            .WithMany(w => w.Locations)
            .HasForeignKey(l => l.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
