namespace eb4370u202319440.API.Logistics.Domain.Model.Queries;

/// <summary>
/// Query to retrieve a rider by identifier.
/// </summary>
/// <param name="RiderId">The rider identifier.</param>
public record GetRiderByIdQuery(int RiderId);
