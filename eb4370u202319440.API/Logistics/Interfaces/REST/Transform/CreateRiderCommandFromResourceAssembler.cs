using eb4370u202319440.API.Logistics.Domain.Model.Commands;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;
using eb4370u202319440.API.Logistics.Interfaces.REST.Resources;

namespace eb4370u202319440.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles rider commands from REST resources.
/// </summary>
public static class CreateRiderCommandFromResourceAssembler
{
    /// <summary>
    /// Maps a create rider resource to its application command.
    /// </summary>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The assembled command.</returns>
    public static CreateRiderCommand ToCommandFromResource(CreateRiderResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        return new CreateRiderCommand(
            new VehiclePlate(resource.VehiclePlate),
            resource.IsAvailable,
            DeliveryZoneMapper.FromApiValue(resource.DeliveryZone));
    }
}
