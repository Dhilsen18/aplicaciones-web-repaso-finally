using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;
using eb4370u202319440.API.Logistics.Domain.Repositories;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using eb4370u202319440.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eb4370u202319440.API.Logistics.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// EF Core repository for Rider aggregate persistence.
/// </summary>
public class RiderRepository(AppDbContext context)
    : BaseRepository<Rider>(context), IRiderRepository
{
    /// <inheritdoc />
    public async Task<Rider?> FindByVehiclePlateAsync(VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Rider>()
            .FirstOrDefaultAsync(rider => rider.VehiclePlate == vehiclePlate, cancellationToken);
    }
}
