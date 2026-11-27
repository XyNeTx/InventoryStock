using System;

namespace InventoryStock.Api.Entities;

public class Warehouse
{
    public Guid WarehouseId { get; set; }
    public required string WarehouseCode { get; set; }
    public required string WarehouseName { get; set; }
    public required string WarehouseAddress { get; set; }
    public ICollection<Location> Locations { get; set; } = new List<Location>();
}
