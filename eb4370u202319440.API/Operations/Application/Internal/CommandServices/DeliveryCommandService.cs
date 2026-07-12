using eb4370u202319440.API.Operations.Application.Errors;
using eb4370u202319440.API.Operations.Application.Services;
using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.Commands;
using eb4370u202319440.API.Operations.Domain.Repositories;
using eb4370u202319440.API.Shared.Application.Patterns;
using eb4370u202319440.API.Shared.Domain.Repositories;

namespace eb4370u202319440.API.Operations.Application.Internal.CommandServices;

/// <summary>
/// Application service that handles delivery creation commands.
/// </summary>
public class DeliveryCommandService(
    IDeliveryRepository deliveryRepository,
    ICustomerRepository customerRepository,
    ILogisticsContextFacade logisticsContextFacade,
    IUnitOfWork unitOfWork,
    ILogger<DeliveryCommandService> logger) : IDeliveryCommandService
{
    /// <inheritdoc />
    public async Task<Result<Delivery, CreateDeliveryError>> Handle(CreateDeliveryCommand command,
        CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.FindByIdAsync(command.CustomerId, cancellationToken);
        if (customer is null)
        {
            logger.LogWarning("Customer {CustomerId} not found while creating delivery", command.CustomerId);
            return new Result<Delivery, CreateDeliveryError>.Failure(CreateDeliveryError.CustomerNotFound);
        }

        var riderSnapshot = await logisticsContextFacade.GetRiderAvailabilityAsync(command.RiderId, cancellationToken);
        if (riderSnapshot is null)
        {
            logger.LogWarning("Rider {RiderId} not found while creating delivery", command.RiderId);
            return new Result<Delivery, CreateDeliveryError>.Failure(CreateDeliveryError.RiderNotFound);
        }

        if (!riderSnapshot.IsAvailable)
        {
            logger.LogWarning("Rider {RiderId} is not available for delivery assignment", command.RiderId);
            return new Result<Delivery, CreateDeliveryError>.Failure(CreateDeliveryError.RiderNotAvailable);
        }

        if (await deliveryRepository.ExistsActiveDeliveryByCustomerIdAsync(command.CustomerId, cancellationToken))
        {
            logger.LogWarning("Customer {CustomerId} already has an active delivery", command.CustomerId);
            return new Result<Delivery, CreateDeliveryError>.Failure(CreateDeliveryError.ActiveDeliveryExists);
        }

        try
        {
            var delivery = new Delivery(command);
            await deliveryRepository.AddAsync(delivery, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<Delivery, CreateDeliveryError>.Success(delivery);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating delivery for customer {CustomerId} and rider {RiderId}",
                command.CustomerId,
                command.RiderId);
            return new Result<Delivery, CreateDeliveryError>.Failure(CreateDeliveryError.UnexpectedError);
        }
    }
}
