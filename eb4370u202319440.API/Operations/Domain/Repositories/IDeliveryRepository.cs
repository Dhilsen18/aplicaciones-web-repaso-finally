using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.Entities;

namespace eb4370u202319440.API.Operations.Domain.Repositories;

/// <summary>
/// Repository contract for Delivery aggregate persistence.
/// </summary>
public interface IDeliveryRepository
{
    /// <summary>
    /// Adds a new delivery to the persistence context.
    /// </summary>
    /// <param name="delivery">The delivery to add.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    Task AddAsync(Delivery delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether a customer already has an active delivery.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>True when an active delivery exists; otherwise, false.</returns>
    Task<bool> ExistsActiveDeliveryByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Repository contract for Customer entity persistence.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Finds a customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The customer if found; otherwise, null.</returns>
    Task<Customer?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
}
