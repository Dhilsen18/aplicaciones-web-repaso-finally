using eb4370u202319440.API.Shared.Domain.Repositories;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Unit of work implementation backed by EF Core.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
