using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace eb4370u202319440.API.Logistics.Interfaces.REST.Swagger;

/// <summary>
/// Adds sample values and valid enums to rider endpoints in Swagger UI.
/// </summary>
public class RiderSwaggerExampleFilter : IOperationFilter
{
    private static readonly string[] ValidDeliveryZones =
    [
        "LIMA_NORTE",
        "LIMA_SUR",
        "LIMA_ESTE",
        "LIMA_OESTE",
        "CALLAO"
    ];

    /// <inheritdoc />
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.Name == "CreateRider" &&
            operation.RequestBody?.Content.TryGetValue("application/json", out var requestContent) == true)
        {
            requestContent.Example = new OpenApiObject
            {
                ["vehiclePlate"] = new OpenApiString("ABC-1234"),
                ["isAvailable"] = new OpenApiBoolean(true),
                ["deliveryZone"] = new OpenApiString("LIMA_NORTE")
            };

            if (requestContent.Schema?.Properties is not null &&
                requestContent.Schema.Properties.TryGetValue("deliveryZone", out var deliveryZoneSchema))
            {
                deliveryZoneSchema.Enum = ValidDeliveryZones
                    .Select(zone => (IOpenApiAny)new OpenApiString(zone))
                    .ToList();
                deliveryZoneSchema.Example = new OpenApiString("LIMA_NORTE");
            }
        }

        if (context.MethodInfo.Name == "GetRiderById")
        {
            var idParameter = operation.Parameters.FirstOrDefault(parameter => parameter.Name == "id");
            if (idParameter is not null)
                idParameter.Example = new OpenApiInteger(1);
        }
    }
}
