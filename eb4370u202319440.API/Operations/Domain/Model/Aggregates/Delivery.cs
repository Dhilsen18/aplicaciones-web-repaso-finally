using eb4370u202319440.API.Operations.Domain.Model.Commands;
using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Operations.Domain.Model.Aggregates;

/// <summary>
/// Delivery aggregate root for the operations bounded context.
/// </summary>
public partial class Delivery
{
    /// <summary>
    /// Protected parameterless constructor for EF Core.
    /// </summary>
    protected Delivery()
    {
    }

    /// <summary>
    /// Creates a delivery from a creation command.
    /// </summary>
    /// <param name="command">The create delivery command.</param>
    public Delivery(CreateDeliveryCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        CustomerId = command.CustomerId;
        RiderId = command.RiderId;
        State = command.State;
        ScheduledAt = command.State == DeliveryState.Scheduled ? DateTime.UtcNow : null;
    }

    /// <summary>
    /// Gets the server-generated delivery identifier.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Gets the customer identifier.
    /// </summary>
    public int CustomerId { get; private set; }

    /// <summary>
    /// Gets the rider identifier.
    /// </summary>
    public int RiderId { get; private set; }

    /// <summary>
    /// Gets the scheduled date when the delivery is scheduled.
    /// </summary>
    public DateTime? ScheduledAt { get; private set; }

    /// <summary>
    /// Gets the delivery state.
    /// </summary>
    public DeliveryState State { get; private set; }
}
