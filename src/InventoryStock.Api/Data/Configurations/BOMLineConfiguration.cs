using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class BOMLineConfiguration : IEntityTypeConfiguration<BOMLine>
{
    public void Configure(EntityTypeBuilder<BOMLine> builder)
    {
        builder.ToTable("BomLine", t =>
        {
            t.HasCheckConstraint("CK_BomLine_NoSelfReference", "[ParentPartId] <> [ChildPartId]");
            t.HasCheckConstraint("CK_BomLine_QtyPer_Positive", "[QtyPer] > 0");
        });
        builder.HasKey(b => b.BOMLineId);

        builder.Property(b => b.QtyPer)
            .IsRequired();

        builder.HasOne(b => b.ParentPart)
            .WithMany(p => p.ParentBOMLines)
            .HasForeignKey(b => b.ParentPartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ChildPart)
            .WithMany(p => p.ChildBOMLines)
            .HasForeignKey(b => b.ChildPartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x=> new { x.ParentPartId, x.ChildPartId }).IsUnique();    
    }
}
