using eb4370u202319440.API.Logistics.Application.Services;
using eb4370u202319440.API.Logistics.Domain.Model.Queries;
using eb4370u202319440.API.Operations.Application.ACL;
using eb4370u202319440.API.Operations.Application.Services;

namespace eb4370u202319440.API.Operations.Application.Internal.ACL;

/// <summary>
/// Anti-corruption layer implementation that translates logistics data for operations.
/// </summary>
public class LogisticsContextFacade(IRiderQueryService riderQueryService) : ILogisticsContextFacade
{
    /// <inheritdoc />
    public async Task<RiderAvailabilitySnapshot?> GetRiderAvailabilityAsync(int riderId,
        CancellationToken cancellationToken = default)
    {
        var rider = await riderQueryService.Handle(new GetRiderByIdQuery(riderId), cancellationToken);
        if (rider is null)
            return null;

        return new RiderAvailabilitySnapshot(rider.Id, rider.IsAvailable);
    }
}
