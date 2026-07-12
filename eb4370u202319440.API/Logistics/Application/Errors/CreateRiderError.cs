namespace eb4370u202319440.API.Logistics.Application.Errors;

/// <summary>
/// Error codes for rider creation operations.
/// </summary>
public enum CreateRiderError
{
    /// <summary>
    /// A rider with the same vehicle plate already exists.
    /// </summary>
    DuplicateVehiclePlate,

    /// <summary>
    /// An unexpected error occurred while creating the rider.
    /// </summary>
    UnexpectedError
}
