using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InventoryStock.Api.Data.Converters;

public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    static DateTime ToUtc(DateTime dateTime) => dateTime.Kind switch
    {
        DateTimeKind.Utc => dateTime,
        DateTimeKind.Local => dateTime.ToUniversalTime(),
        DateTimeKind.Unspecified => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc),
        _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc),
    };
    public UtcDateTimeConverter() : base(
            convertToProviderExpression: v => ToUtc(v),
            convertFromProviderExpression: v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        )
    {
    }
}
