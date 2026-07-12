using System.Net.Mime;
using eb4370u202319440.API.Operations.Application.Services;
using eb4370u202319440.API.Operations.Interfaces.REST.Resources;
using eb4370u202319440.API.Operations.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace eb4370u202319440.API.Operations.Interfaces.REST;

/// <summary>
/// REST controller for delivery operations nested under riders.
/// </summary>
[ApiController]
[Route("api/v1/riders/{riderId:int}/deliveries")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Deliveries")]
public class DeliveriesController(
    IDeliveryCommandService deliveryCommandService,
    ILogger<DeliveriesController> logger) : ControllerBase
{
    /// <summary>
    /// Creates a delivery for the specified rider.
    /// </summary>
    /// <param name="riderId">The rider identifier from the route.</param>
    /// <param name="resource">The delivery creation payload.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created delivery.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a delivery",
        Description = "Registers a delivery for the given rider. Test with riderId=1, customerId=1, state=SCHEDULED.")]
    [SwaggerResponse(201, "Delivery created", typeof(DeliveryResource))]
    [SwaggerResponse(400, "Invalid request payload")]
    [SwaggerResponse(404, "Rider or customer not found")]
    [SwaggerResponse(409, "Business rule violation")]
    public async Task<ActionResult> CreateDelivery(int riderId, [FromBody] CreateDeliveryResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = CreateDeliveryCommandFromResourceAssembler.ToCommandFromResource(riderId, resource);
            var result = await deliveryCommandService.Handle(command, cancellationToken);
            return ActionResultFromCreateDeliveryResultAssembler.ToActionResultFromCreateDeliveryResult(result, this);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while creating delivery for rider {RiderId}", riderId);
            return BadRequest(ex.Message);
        }
    }
}
