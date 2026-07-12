using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.Entities;
using eb4370u202319440.API.Operations.Domain.Repositories;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eb4370u202319440.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// EF Core repository for Delivery aggregate persistence.
/// </summary>
public class DeliveryRepository(AppDbContext context)
    : BaseRepository<Delivery>(context), IDeliveryRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsActiveDeliveryByCustomerIdAsync(int customerId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Delivery>()
            .AnyAsync(delivery => delivery.CustomerId == customerId, cancellationToken);
    }
}

/// <summary>
/// EF Core repository for Customer entity persistence.
/// </summary>
public class CustomerRepository(AppDbContext context)
    : BaseRepository<Customer>(context), ICustomerRepository;
