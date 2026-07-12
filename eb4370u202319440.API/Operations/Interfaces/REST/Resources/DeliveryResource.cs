namespace eb4370u202319440.API.Operations.Interfaces.REST.Resources;

/// <summary>
/// Resource returned by delivery endpoints.
/// </summary>
/// <param name="Id">The delivery identifier.</param>
/// <param name="CustomerId">The customer identifier.</param>
/// <param name="RiderId">The rider identifier.</param>
/// <param name="ScheduledAt">The scheduled date when applicable.</param>
/// <param name="State">The delivery state.</param>
public record DeliveryResource(int Id, int CustomerId, int RiderId, DateTime? ScheduledAt, string State);
