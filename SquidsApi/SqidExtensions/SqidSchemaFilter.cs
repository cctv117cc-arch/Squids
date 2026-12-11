using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text.Json.Nodes;

namespace SquidsApi.SqidExtensions;

/// <summary>
/// For openAPI schema transformation, to change the type of properties/parameters 
/// that are marked with [Sqid] or [FromSqid] from int to string in the generated OpenAPI documentation.
/// </summary>
public class SqidSchemaFilter : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
         OpenApiSchema schema,
         OpenApiSchemaTransformerContext context,
         CancellationToken cancellationToken)
    {
        // 
        var hasSqidAttr = context.JsonPropertyInfo?.AttributeProvider?
            .IsDefined(typeof(SqidAttribute), inherit: true) == true;

        // 
        var hasFromSqidAttr = false;
        if (context.ParameterDescription?.ParameterDescriptor is ControllerParameterDescriptor paramDesc)
        {
            hasFromSqidAttr = paramDesc.ParameterInfo.GetCustomAttribute<FromSqidAttribute>() != null;
        }

        // 
        if (!hasSqidAttr && !hasFromSqidAttr)
        {
            return Task.CompletedTask;
        }

        var targetType = context.JsonTypeInfo.Type;

        // 
        schema.Format = null;

        // 
        if (targetType == typeof(List<int>) || targetType == typeof(IEnumerable<int>) || targetType == typeof(int[]))
        {
            schema.Type = JsonSchemaType.Array;
            schema.Items = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Example = JsonValue.Create("B4aajs9Q")
            };
        }
        // 
        else
        {
            var isNullable = targetType == typeof(int?) || (schema.Type?.HasFlag(JsonSchemaType.Null) == true);
            schema.Type = isNullable
                ? JsonSchemaType.String | JsonSchemaType.Null
                : JsonSchemaType.String;
            schema.Example = JsonValue.Create("B4aajs9Q");
        }

        return Task.CompletedTask;
    }
}