using eb4370u202319440.API.Logistics.Domain.Model.Commands;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Logistics.Domain.Model.Aggregates;

/// <summary>
/// Rider aggregate root for the logistics bounded context.
/// </summary>
/// <remarks>
/// Author: Dhilsen Armil Mallqui Vilca
/// </remarks>
public partial class Rider
{
    /// <summary>
    /// Protected parameterless constructor for EF Core.
    /// </summary>
    protected Rider()
    {
        VehiclePlate = null!;
    }

    /// <summary>
    /// Creates a rider from a creation command.
    /// </summary>
    /// <param name="command">The create rider command.</param>
    public Rider(CreateRiderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        VehiclePlate = command.VehiclePlate;
        IsAvailable = command.IsAvailable;
        DeliveryZone = command.DeliveryZone;
    }

    /// <summary>
    /// Gets the server-generated rider identifier.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Gets the rider vehicle plate.
    /// </summary>
    public VehiclePlate VehiclePlate { get; private set; }

    /// <summary>
    /// Gets whether the rider is available for delivery assignments.
    /// </summary>
    public bool IsAvailable { get; private set; }

    /// <summary>
    /// Gets the rider delivery zone.
    /// </summary>
    public DeliveryZone DeliveryZone { get; private set; }
}
