using eb4370u202319440.API.Logistics.Application.Errors;
using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Shared.Application.Patterns;
using Microsoft.AspNetCore.Mvc;

namespace eb4370u202319440.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles HTTP action results from rider creation outcomes.
/// </summary>
public static class ActionResultFromCreateRiderResultAssembler
{
    /// <summary>
    /// Maps a create rider result to an HTTP action result.
    /// </summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The controller instance.</param>
    /// <param name="getRiderByIdActionName">The action name used for the location header.</param>
    /// <returns>The HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateRiderResult(
        Result<Rider, CreateRiderError> result,
        ControllerBase controller,
        string getRiderByIdActionName) =>
        result switch
        {
            Result<Rider, CreateRiderError>.Success success =>
                controller.CreatedAtAction(
                    getRiderByIdActionName,
                    new { id = success.Value.Id },
                    RiderResourceFromEntityAssembler.ToResourceFromEntity(success.Value)),

            Result<Rider, CreateRiderError>.Failure failure =>
                failure.Error switch
                {
                    CreateRiderError.DuplicateVehiclePlate =>
                        controller.Conflict("A rider with the same vehicle plate already exists."),

                    CreateRiderError.UnexpectedError =>
                        controller.Problem(
                            title: "Unexpected server error",
                            detail: "An unexpected error occurred while creating the rider.",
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
