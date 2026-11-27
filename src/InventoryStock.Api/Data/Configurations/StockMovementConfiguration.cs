using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovement",t =>
        {
            t.HasCheckConstraint("CK_StockMovement_Qty_NotZero", "[Qty] <> 0");
        });

        builder.HasKey(sm => sm.MovementId);

        builder.Property(x => x.MovedBy).HasMaxLength(50);
        builder.Property(x => x.RefDocType).HasMaxLength(20);
        builder.Property(x => x.RefDocNo).HasMaxLength(50);

        builder.Property(sm => sm.MovementType)
            .IsRequired();

        builder.HasOne(sm => sm.Part)
            .WithMany()
            .HasForeignKey(sm => sm.PartId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sm => sm.Location)
            .WithMany()
            .HasForeignKey(sm => sm.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sm => sm.WorkOrder)
            .WithMany()
            .HasForeignKey(sm => sm.WorkOrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
