using System;

namespace InventoryStock.Api.Entities;

public class Location
{
    public Guid LocationId { get; set; }
    public Guid WarehouseId { get; set; }
    public required string LocationCode { get; set; }
    public required string LocationName { get; set; }
    public required LocationEnum LocationType { get; set; }

    public Warehouse Warehouse { get; set; } = null!;
}

/// <summary>
    /// Location Type Enum
    /// </summary>
public enum LocationEnum
{
    Storage,
    Receiving,
    QC
}