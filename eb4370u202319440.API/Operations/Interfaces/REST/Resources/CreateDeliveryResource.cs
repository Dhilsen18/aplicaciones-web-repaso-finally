using Swashbuckle.AspNetCore.Annotations;

namespace eb4370u202319440.API.Operations.Interfaces.REST.Resources;

/// <summary>
/// Resource used to create a delivery.
/// </summary>
/// <param name="CustomerId">The customer identifier.</param>
/// <param name="State">The delivery state.</param>
[SwaggerSchema(Description = "Payload to register a delivery. Example: customerId=1, state=SCHEDULED")]
public record CreateDeliveryResource(
    [SwaggerParameter(Description = "Existing customer id (e.g. 1, 2 or 3)")]
    int CustomerId,
    [SwaggerParameter(Description = "PENDING or SCHEDULED (e.g. SCHEDULED)")]
    string State);
