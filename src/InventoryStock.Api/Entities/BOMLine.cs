using System;

namespace InventoryStock.Api.Entities;

public class BOMLine
{
    public Guid BOMLineId { get; set; }
    public Guid ParentPartId { get; set; }
    public Guid ChildPartId { get; set; }
    public decimal QtyPer { get; set; }

    public Part ParentPart { get; set; } = null!;
    public Part ChildPart { get; set; } = null!;
}
