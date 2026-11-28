using InventoryStock.Api.Data;

namespace InventoryStock.Api.Features.Dev;

public static class DevEndpoints
{
    public static IEndpointRouteBuilder MapDevEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/dev")
                        .WithTags("DEVs");

        group.MapGet("/model-check", ModelCheckAsync)
        .WithName("ModelCheck")
        .WithSummary("ใช้เพื่อเช็ค Model ตอน Dev");


        return app;
    }

    private static IResult ModelCheckAsync(InventoryDbContext db, CancellationToken ct)
    {
        return TypedResults.Ok(db.Model.GetEntityTypes()
            .SelectMany(e => e.GetProperties())
            .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?))
            .Select(p => new
            {
                entity = p.DeclaringType.ClrType.Name,
                property = p.Name,
                clrType = p.ClrType.Name,
                converter = p.GetValueConverter()?.GetType().Name
            }));
    }
}
