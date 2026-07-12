namespace eb4370u202319440.API.Operations.Application.ACL;

/// <summary>
/// Anti-corruption layer view of rider availability from the logistics bounded context.
/// </summary>
/// <param name="RiderId">The rider identifier.</param>
/// <param name="IsAvailable">Whether the rider is available for assignments.</param>
public record RiderAvailabilitySnapshot(int RiderId, bool IsAvailable);
