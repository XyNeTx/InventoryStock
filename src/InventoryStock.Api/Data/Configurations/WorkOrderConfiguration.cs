using System;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryStock.Api.Data.Configurations;

public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable("WorkOrder", t =>
        {
            t.HasCheckConstraint("CK_WorkOrder_Qty_Positive", "[Qty] > 0");
        });

        builder.HasKey(wo => wo.WorkOrderId);

        builder.Property(wo => wo.WorkOrderNo)
            .IsRequired()
            .HasMaxLength(50);
        builder.HasIndex(wo => wo.WorkOrderNo).IsUnique();

        builder.HasOne(w => w.Part)
            .WithMany()
            .HasForeignKey(w => w.PartId)
            .OnDelete(DeleteBehavior.Restrict);
        
    }
}
