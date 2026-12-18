using System.Text.RegularExpressions;

namespace TripService.Domain.ValueObjects;

public sealed record StateCode
{
    private const string StatePattern = @"^[A-Z]{2}\z";
    public string Value { get; }
    private StateCode(string value) => Value = value;    

    public static StateCode Create(string value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentException("State code must be two uppercase letters", nameof(value));
        }

        return new StateCode(value);
    }

    public static bool IsValid(string? value) 
    {
        return value is not null && Regex.IsMatch(value, StatePattern);
    }

    public override string ToString()
    {
        return Value;
    }
}
