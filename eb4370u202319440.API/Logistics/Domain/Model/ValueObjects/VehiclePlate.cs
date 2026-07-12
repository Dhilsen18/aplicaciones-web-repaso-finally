using System.Text.RegularExpressions;

namespace eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;

/// <summary>
/// Value object representing a validated vehicle plate.
/// </summary>
public sealed partial record VehiclePlate
{
    private const string Pattern = @"^[A-Z]{3}-\d{4}$";

    /// <summary>
    /// Initializes a new vehicle plate value object.
    /// </summary>
    /// <param name="value">The plate value in ABC-1234 format.</param>
    /// <exception cref="ArgumentException">Thrown when the value is invalid.</exception>
    public VehiclePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Vehicle plate cannot be null or empty.", nameof(value));

        if (!VehiclePlateRegex().IsMatch(value))
            throw new ArgumentException("Vehicle plate must follow the ABC-1234 format.", nameof(value));

        Value = value;
    }

    /// <summary>
    /// Gets the underlying plate value.
    /// </summary>
    public string Value { get; }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex(Pattern)]
    private static partial Regex VehiclePlateRegex();
}
