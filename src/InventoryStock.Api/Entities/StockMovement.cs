using System;

namespace InventoryStock.Api.Entities;

public class StockMovement
{
    public long MovementId { get; set; }
    public Guid PartId { get; set; }
    public Guid LocationId { get; set; }
    public MovementType MovementType { get; set; } // IN, OUT, TRANSFER, ADJUST
    public decimal Qty { get; set; } // signed
    public decimal BalanceAfter { get; set; }
    public Guid? WorkOrderId { get; set; } // nullable
    public string? RefDocType { get; set; }
    public string? RefDocNo { get; set; }
    public DateTime MovedAt { get; set; }
    public required string MovedBy { get; set; }

    public Part Part { get; set; } = null!;
    public Location Location { get; set; } = null!;
    public WorkOrder? WorkOrder { get; set; } // nullable
}

public enum MovementType
{
    In,
    Out,
    Transfer,
    Adjust
}