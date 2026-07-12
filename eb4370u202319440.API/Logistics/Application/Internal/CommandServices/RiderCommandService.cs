using eb4370u202319440.API.Logistics.Application.Errors;
using eb4370u202319440.API.Logistics.Application.Services;
using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.Commands;
using eb4370u202319440.API.Logistics.Domain.Repositories;
using eb4370u202319440.API.Shared.Application.Patterns;
using eb4370u202319440.API.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eb4370u202319440.API.Logistics.Application.Internal.CommandServices;

/// <summary>
/// Application service that handles rider creation commands.
/// </summary>
public class RiderCommandService(
    IRiderRepository riderRepository,
    IUnitOfWork unitOfWork,
    ILogger<RiderCommandService> logger) : IRiderCommandService
{
    /// <inheritdoc />
    public async Task<Result<Rider, CreateRiderError>> Handle(CreateRiderCommand command,
        CancellationToken cancellationToken = default)
    {
        var existingRider = await riderRepository.FindByVehiclePlateAsync(command.VehiclePlate, cancellationToken);
        if (existingRider is not null)
        {
            logger.LogWarning("Duplicate vehicle plate rejected: {VehiclePlate}", command.VehiclePlate.Value);
            return new Result<Rider, CreateRiderError>.Failure(CreateRiderError.DuplicateVehiclePlate);
        }

        try
        {
            var rider = new Rider(command);
            await riderRepository.AddAsync(rider, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<Rider, CreateRiderError>.Success(rider);
        }
        catch (DbUpdateException ex) when (IsDuplicateKeyViolation(ex))
        {
            logger.LogWarning(ex, "Duplicate key violation creating rider with plate {VehiclePlate}",
                command.VehiclePlate.Value);
            return new Result<Rider, CreateRiderError>.Failure(CreateRiderError.DuplicateVehiclePlate);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating rider with plate {VehiclePlate}",
                command.VehiclePlate.Value);
            return new Result<Rider, CreateRiderError>.Failure(CreateRiderError.UnexpectedError);
        }
    }

    private static bool IsDuplicateKeyViolation(DbUpdateException exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (!string.Equals(current.GetType().Name, "MySqlException", StringComparison.Ordinal))
                continue;

            var numberProperty = current.GetType().GetProperty("Number");
            if (numberProperty?.PropertyType == typeof(int) &&
                numberProperty.GetValue(current) is int errorCode &&
                errorCode == 1062)
                return true;
        }

        return false;
    }
}
