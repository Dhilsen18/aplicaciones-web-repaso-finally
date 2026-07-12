using System.Net.Mime;
using eb4370u202319440.API.Logistics.Application.Services;
using eb4370u202319440.API.Logistics.Domain.Model.Queries;
using eb4370u202319440.API.Logistics.Interfaces.REST.Resources;
using eb4370u202319440.API.Logistics.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace eb4370u202319440.API.Logistics.Interfaces.REST;

/// <summary>
/// REST controller for rider operations.
/// </summary>
/// <remarks>
/// Author: Dhilsen Armil Mallqui Vilca
/// </remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Riders")]
public class RidersController(
    IRiderCommandService riderCommandService,
    IRiderQueryService riderQueryService,
    ILogger<RidersController> logger) : ControllerBase
{
    /// <summary>
    /// Creates a new rider.
    /// </summary>
    /// <param name="resource">The rider creation payload.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created rider.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a rider",
        Description = "Registers a new rider. Test with: {\"vehiclePlate\":\"ABC-1234\",\"isAvailable\":true,\"deliveryZone\":\"LIMA_NORTE\"}")]
    [SwaggerResponse(201, "Rider created", typeof(RiderResource))]
    [SwaggerResponse(400, "Invalid request payload")]
    [SwaggerResponse(409, "Vehicle plate already exists")]
    public async Task<ActionResult> CreateRider([FromBody] CreateRiderResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = CreateRiderCommandFromResourceAssembler.ToCommandFromResource(resource);
            var result = await riderCommandService.Handle(command, cancellationToken);
            return ActionResultFromCreateRiderResultAssembler.ToActionResultFromCreateRiderResult(
                result,
                this,
                nameof(GetRiderById));
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while creating rider with plate {VehiclePlate}",
                resource.VehiclePlate);
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Gets a rider by identifier.
    /// </summary>
    /// <param name="id">The rider identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The rider if found.</returns>
    [HttpGet("{id:int}")]
    [SwaggerOperation(
        Summary = "Get rider by id",
        Description = "Returns a rider by id. First create one with POST, then try id=1.")]
    [SwaggerResponse(200, "Rider found", typeof(RiderResource))]
    [SwaggerResponse(404, "Rider not found")]
    public async Task<ActionResult> GetRiderById(
        [SwaggerParameter(Description = "Rider id from POST response (e.g. 1)")] int id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetRiderByIdQuery(id);
        var rider = await riderQueryService.Handle(query, cancellationToken);
        if (rider is null)
            return NotFound();

        return Ok(RiderResourceFromEntityAssembler.ToResourceFromEntity(rider));
    }
}
