namespace TripService.Domain.ValueObjects;

public sealed record TimeZoneId
{
    public string Value { get; }
    private TimeZoneId(string value) => Value = value;

    public static TimeZoneId Create(string value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentException("Time zone must be a valid IANA name, for example America/Chicago", nameof(value));
        }

        return new TimeZoneId(value);
    }

    public static bool IsValid(string? value)
    {
        return value is not null && TimeZoneInfo.TryConvertIanaIdToWindowsId(value, out _);
    }

    public override string ToString()
    {
        return Value;
    }
}
