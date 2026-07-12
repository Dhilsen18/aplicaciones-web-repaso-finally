using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Logistics.Domain.Repositories;

/// <summary>
/// Repository contract for Rider aggregate persistence.
/// </summary>
public interface IRiderRepository
{
    /// <summary>
    /// Adds a new rider to the persistence context.
    /// </summary>
    /// <param name="rider">The rider to add.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    Task AddAsync(Rider rider, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a rider by identifier.
    /// </summary>
    /// <param name="id">The rider identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The rider if found; otherwise, null.</returns>
    Task<Rider?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a rider by vehicle plate.
    /// </summary>
    /// <param name="vehiclePlate">The vehicle plate value object.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The rider if found; otherwise, null.</returns>
    Task<Rider?> FindByVehiclePlateAsync(VehiclePlate vehiclePlate, CancellationToken cancellationToken = default);
}
