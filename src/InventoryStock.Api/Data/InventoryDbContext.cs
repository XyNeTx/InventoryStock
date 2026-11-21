using System;
using Microsoft.EntityFrameworkCore;

namespace InventoryStock.Api.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    
}
