using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.Queries;

namespace eb4370u202319440.API.Logistics.Application.Services;

/// <summary>
/// Query service contract for rider read operations.
/// </summary>
public interface IRiderQueryService
{
    /// <summary>
    /// Handles the get rider by id query.
    /// </summary>
    /// <param name="query">The query instance.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The rider if found; otherwise, null.</returns>
    Task<Rider?> Handle(GetRiderByIdQuery query, CancellationToken cancellationToken = default);
}
