using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class PartConfiguration : IEntityTypeConfiguration<Part>
{
    public void Configure(EntityTypeBuilder<Part> builder)
    {
        builder.ToTable("Part");

        builder.HasKey(p => p.PartId);
        builder.HasIndex(p => p.PartCode).IsUnique();

        builder.Property(p => p.PartCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.PartName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.PartType)
            .IsRequired();

        builder.Property(p => p.UnitOfMeasure)
            .IsRequired()
            .HasMaxLength(20);
    }
}
