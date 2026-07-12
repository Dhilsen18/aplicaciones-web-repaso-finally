namespace eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;

/// <summary>
/// Helper methods for delivery zone conversions.
/// </summary>
public static class DeliveryZoneMapper
{
    /// <summary>
    /// Converts a delivery zone enum value to its API representation.
    /// </summary>
    /// <param name="deliveryZone">The delivery zone enum value.</param>
    /// <returns>The API string representation.</returns>
    public static string ToApiValue(DeliveryZone deliveryZone) =>
        deliveryZone switch
        {
            DeliveryZone.LimaNorte => "LIMA_NORTE",
            DeliveryZone.LimaSur => "LIMA_SUR",
            DeliveryZone.LimaEste => "LIMA_ESTE",
            DeliveryZone.LimaOeste => "LIMA_OESTE",
            DeliveryZone.Callao => "CALLAO",
            _ => throw new ArgumentOutOfRangeException(nameof(deliveryZone), deliveryZone, null)
        };

    /// <summary>
    /// Parses an API delivery zone value into its enum representation.
    /// </summary>
    /// <param name="value">The API string value.</param>
    /// <returns>The delivery zone enum value.</returns>
    public static DeliveryZone FromApiValue(string value) =>
        value?.ToUpperInvariant() switch
        {
            "LIMA_NORTE" => DeliveryZone.LimaNorte,
            "LIMA_SUR" => DeliveryZone.LimaSur,
            "LIMA_ESTE" => DeliveryZone.LimaEste,
            "LIMA_OESTE" => DeliveryZone.LimaOeste,
            "CALLAO" => DeliveryZone.Callao,
            _ => throw new ArgumentException(
                $"Invalid delivery zone: {value}. Valid values: LIMA_NORTE, LIMA_SUR, LIMA_ESTE, LIMA_OESTE, CALLAO.",
                nameof(value))
        };
}
