namespace InventoryStock.Api.Entities;

public class WorkOrder
{
    public Guid WorkOrderId { get; set; }
    public required string WorkOrderNo { get; set; }
    public Guid PartId { get; set; }
    public decimal Qty { get; set; }
    public required WorkOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Part Part { get; set; } = null!;
    public DateTime? CompletedAt { get; set; }
}

public enum WorkOrderStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}
