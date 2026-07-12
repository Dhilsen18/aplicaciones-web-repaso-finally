using eb4370u202319440.API.Operations.Application.Errors;
using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Shared.Application.Patterns;
using Microsoft.AspNetCore.Mvc;

namespace eb4370u202319440.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles HTTP action results from delivery creation outcomes.
/// </summary>
public static class ActionResultFromCreateDeliveryResultAssembler
{
    /// <summary>
    /// Maps a create delivery result to an HTTP action result.
    /// </summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The controller instance.</param>
    /// <returns>The HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateDeliveryResult(
        Result<Delivery, CreateDeliveryError> result,
        ControllerBase controller) =>
        result switch
        {
            Result<Delivery, CreateDeliveryError>.Success success =>
                controller.StatusCode(
                    StatusCodes.Status201Created,
                    DeliveryResourceFromEntityAssembler.ToResourceFromEntity(success.Value)),

            Result<Delivery, CreateDeliveryError>.Failure failure =>
                failure.Error switch
                {
                    CreateDeliveryError.RiderNotFound =>
                        controller.NotFound("The referenced rider does not exist."),

                    CreateDeliveryError.RiderNotAvailable =>
                        controller.Conflict("The referenced rider is not available for assignments."),

                    CreateDeliveryError.CustomerNotFound =>
                        controller.NotFound("The referenced customer does not exist."),

                    CreateDeliveryError.ActiveDeliveryExists =>
                        controller.Conflict("The customer already has an active delivery."),

                    CreateDeliveryError.UnexpectedError =>
                        controller.Problem(
                            title: "Unexpected server error",
                            detail: "An unexpected error occurred while creating the delivery.",
                            statusCode: 500),

                    _ => controller.Problem(
                        title: "Unexpected server error",
                        detail: "An unexpected error occurred while processing the request.",
                        statusCode: 500)
                },

            _ => controller.Problem(
                title: "Unexpected server error",
                detail: "An unexpected error occurred while processing the request.",
                statusCode: 500)
        };
}
