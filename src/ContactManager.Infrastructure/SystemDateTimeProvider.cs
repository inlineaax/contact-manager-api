using ContactManager.Domain.Common;

namespace ContactManager.Infrastructure;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
    public DateTime UtcNow => DateTime.UtcNow;
}
