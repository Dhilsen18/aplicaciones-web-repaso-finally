using eb4370u202319440.API.Logistics.Application.Services;
using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.Queries;
using eb4370u202319440.API.Logistics.Domain.Repositories;

namespace eb4370u202319440.API.Logistics.Application.Internal.QueryServices;

/// <summary>
/// Application service that handles rider read queries.
/// </summary>
public class RiderQueryService(IRiderRepository riderRepository) : IRiderQueryService
{
    /// <inheritdoc />
    public async Task<Rider?> Handle(GetRiderByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await riderRepository.FindByIdAsync(query.RiderId, cancellationToken);
    }
}
