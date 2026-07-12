namespace eb4370u202319440.API.Operations.Application.Errors;

/// <summary>
/// Error codes for delivery creation operations.
/// </summary>
public enum CreateDeliveryError
{
    /// <summary>
    /// The referenced rider does not exist.
    /// </summary>
    RiderNotFound,

    /// <summary>
    /// The referenced rider is not available.
    /// </summary>
    RiderNotAvailable,

    /// <summary>
    /// The referenced customer does not exist.
    /// </summary>
    CustomerNotFound,

    /// <summary>
    /// The customer already has an active delivery.
    /// </summary>
    ActiveDeliveryExists,

    /// <summary>
    /// An unexpected error occurred while creating the delivery.
    /// </summary>
    UnexpectedError
}
