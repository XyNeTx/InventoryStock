using System;

namespace InventoryStock.Api.Entities;

public class Part
{
    public Guid PartId { get; set; }
    public required string PartCode { get; set; }
    public required string PartName { get; set; }
    public required string UnitOfMeasure { get; set; }
    public required PartType PartType { get; set; }

    public ICollection<BOMLine> ParentBOMLines { get; set; } = new List<BOMLine>();
    public ICollection<BOMLine> ChildBOMLines { get; set; } = new List<BOMLine>();

    // public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

public enum PartType
{
    RawMaterial,
    FinishedGood,
    SubAssembly,
}
