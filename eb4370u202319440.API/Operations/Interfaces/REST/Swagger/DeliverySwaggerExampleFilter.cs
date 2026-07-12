using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace eb4370u202319440.API.Operations.Interfaces.REST.Swagger;

/// <summary>
/// Adds sample values to delivery endpoints in Swagger UI.
/// </summary>
public class DeliverySwaggerExampleFilter : IOperationFilter
{
    private static readonly string[] ValidStates = ["PENDING", "SCHEDULED"];

    /// <inheritdoc />
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.Name != "CreateDelivery" ||
            operation.RequestBody?.Content.TryGetValue("application/json", out var requestContent) != true)
            return;

        requestContent.Example = new OpenApiObject
        {
            ["customerId"] = new OpenApiInteger(1),
            ["state"] = new OpenApiString("SCHEDULED")
        };

        if (requestContent.Schema?.Properties is not null &&
            requestContent.Schema.Properties.TryGetValue("state", out var stateSchema))
        {
            stateSchema.Enum = ValidStates
                .Select(state => (IOpenApiAny)new OpenApiString(state))
                .ToList();
            stateSchema.Example = new OpenApiString("SCHEDULED");
        }

        var riderIdParameter = operation.Parameters.FirstOrDefault(parameter => parameter.Name == "riderId");
        if (riderIdParameter is not null)
            riderIdParameter.Example = new OpenApiInteger(1);
    }
}
