namespace eb4370u202319440.API.Shared.Domain.Repositories;

/// <summary>
/// Unit of work contract for committing persistence changes.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists all pending changes to the database.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    Task CompleteAsync(CancellationToken cancellationToken = default);
}
