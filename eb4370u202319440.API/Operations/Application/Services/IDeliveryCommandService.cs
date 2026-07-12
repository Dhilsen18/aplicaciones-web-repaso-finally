using eb4370u202319440.API.Operations.Application.Errors;
using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.Commands;
using eb4370u202319440.API.Shared.Application.Patterns;

namespace eb4370u202319440.API.Operations.Application.Services;

/// <summary>
/// Command service contract for delivery write operations.
/// </summary>
public interface IDeliveryCommandService
{
    /// <summary>
    /// Handles the create delivery command.
    /// </summary>
    /// <param name="command">The create delivery command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The operation result.</returns>
    Task<Result<Delivery, CreateDeliveryError>> Handle(CreateDeliveryCommand command,
        CancellationToken cancellationToken = default);
}
