namespace eb4370u202319440.API.Operations.Domain.Model.ValueObjects;

/// <summary>
/// Delivery states supported by URBANFOOD.
/// </summary>
public enum DeliveryState
{
    /// <summary>
    /// Delivery is pending and has no scheduled date.
    /// </summary>
    Pending,

    /// <summary>
    /// Delivery is scheduled with the current timestamp.
    /// </summary>
    Scheduled
}
