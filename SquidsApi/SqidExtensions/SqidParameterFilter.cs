using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text.Json.Nodes;

namespace SquidsApi.SqidExtensions;


public class SqidParameterFilter : IParameterFilter
{
    public void Apply(IOpenApiParameter parameter, ParameterFilterContext context)
    {
        if (parameter is not OpenApiParameter concreteParam) return;

        var hasFromSqid = context.ParameterInfo?.GetCustomAttribute<FromSqidAttribute>() != null
                       || context.PropertyInfo?.GetCustomAttribute<FromSqidAttribute>() != null;

        if (!hasFromSqid) return;

        var paramType = context.ParameterInfo?.ParameterType ?? context.PropertyInfo?.PropertyType;

        if (paramType == typeof(List<int>) || paramType == typeof(IEnumerable<int>) || paramType == typeof(int[]))
        {
            concreteParam.Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.Array,
                Items = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Example = JsonValue.Create("B4aajs9Q")
                }
            };
        }
        else
        {
            var schemaType = paramType == typeof(int?)
                ? JsonSchemaType.String | JsonSchemaType.Null
                : JsonSchemaType.String;

            concreteParam.Schema = new OpenApiSchema
            {
                Type = schemaType,
                Example = JsonValue.Create("B4aajs9Q")
            };
        }
    }
}
