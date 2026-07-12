using eb4370u202319440.API.Logistics.Application.Errors;
using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.Commands;
using eb4370u202319440.API.Shared.Application.Patterns;

namespace eb4370u202319440.API.Logistics.Application.Services;

/// <summary>
/// Command service contract for rider write operations.
/// </summary>
public interface IRiderCommandService
{
    /// <summary>
    /// Handles the create rider command.
    /// </summary>
    /// <param name="command">The create rider command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The operation result.</returns>
    Task<Result<Rider, CreateRiderError>> Handle(CreateRiderCommand command,
        CancellationToken cancellationToken = default);
}
