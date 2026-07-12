using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Operations.Domain.Model.Commands;

/// <summary>
/// Command to create a new delivery.
/// </summary>
/// <param name="CustomerId">The customer identifier.</param>
/// <param name="RiderId">The rider identifier.</param>
/// <param name="State">The delivery state.</param>
public record CreateDeliveryCommand(int CustomerId, int RiderId, DeliveryState State);
