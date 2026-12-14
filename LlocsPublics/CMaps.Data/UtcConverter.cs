using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CMaps.Data;

public class UtcConverter : ValueConverter<DateTime, DateTime>
{
    public UtcConverter()
        : base(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}