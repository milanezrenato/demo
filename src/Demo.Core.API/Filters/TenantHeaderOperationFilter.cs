using System.Collections.Generic;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Demo.Core.API.Filters;

public class TenantHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // 1. Inicialização segura
        if (operation.Parameters == null)
        {
            operation.Parameters = new List<IOpenApiParameter>();
        }

        // 2. Adiciona o Header
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-Tenant-Id",
            In = ParameterLocation.Header,
            Description = "ID do Tenant (CocaCola: 1111... | Adidas: 2222...)",
            Required = true,
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String
            }
        });
    }
}