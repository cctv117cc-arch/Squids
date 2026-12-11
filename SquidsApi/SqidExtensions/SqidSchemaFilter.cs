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
        // 1. Kiểm tra nếu là thuộc tính trong Request/Response DTO (gắn [Sqid])
        var hasSqidAttr = context.JsonPropertyInfo?.AttributeProvider?
            .IsDefined(typeof(SqidAttribute), inherit: true) == true;

        // 2. Kiểm tra nếu là tham số trên Route/Query của Controller (gắn [FromSqid])
        var hasFromSqidAttr = false;
        if (context.ParameterDescription?.ParameterDescriptor is ControllerParameterDescriptor paramDesc)
        {
            hasFromSqidAttr = paramDesc.ParameterInfo.GetCustomAttribute<FromSqidAttribute>() != null;
        }

        // Nếu không gắn attribute nào thì bỏ qua
        if (!hasSqidAttr && !hasFromSqidAttr)
        {
            return Task.CompletedTask;
        }

        var targetType = context.JsonTypeInfo.Type;

        // Xóa format "int32" mặc định của kiểu int
        schema.Format = null;

        // Trường hợp 1: Mảng hoặc List<int>
        if (targetType == typeof(List<int>) || targetType == typeof(IEnumerable<int>) || targetType == typeof(int[]))
        {
            schema.Type = JsonSchemaType.Array;
            schema.Items = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Example = JsonValue.Create("B4aajs9Q")
            };
        }
        // Trường hợp 2: int hoặc int?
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