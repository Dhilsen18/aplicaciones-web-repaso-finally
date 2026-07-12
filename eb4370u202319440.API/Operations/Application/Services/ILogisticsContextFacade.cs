using eb4370u202319440.API.Operations.Application.ACL;

namespace eb4370u202319440.API.Operations.Application.Services;

/// <summary>
/// Anti-corruption layer facade to access logistics capabilities from operations.
/// </summary>
public interface ILogisticsContextFacade
{
    /// <summary>
    /// Retrieves rider availability information from the logistics bounded context.
    /// </summary>
    /// <param name="riderId">The rider identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The rider availability snapshot if found; otherwise, null.</returns>
    Task<RiderAvailabilitySnapshot?> GetRiderAvailabilityAsync(int riderId,
        CancellationToken cancellationToken = default);
}
