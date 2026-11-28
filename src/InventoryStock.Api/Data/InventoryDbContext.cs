using InventoryStock.Api.Data.Converters;
using InventoryStock.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryStock.Api.Data;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Warehouse> Warehouse => Set<Warehouse>();
    public DbSet<Location> Location => Set<Location>();
    public DbSet<Part> Part => Set<Part>();
    public DbSet<BOMLine> BOMLine => Set<BOMLine>();
    public DbSet<StockMovement> StockMovement => Set<StockMovement>();
    public DbSet<WorkOrder> WorkOrder => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // หาทุก class ที่ implement IEntityTypeConfiguration<T> ใน project แล้ว apply ให้อัตโนมัติ
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // ค่ามาตรฐานของทั้งโปรเจค ไฟล์ configuration จะ override เฉพาะตัวที่ต่าง
        configurationBuilder.Properties<decimal>().HavePrecision(18, 4);
        configurationBuilder.Properties<string>().HaveMaxLength(100);
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }
}
