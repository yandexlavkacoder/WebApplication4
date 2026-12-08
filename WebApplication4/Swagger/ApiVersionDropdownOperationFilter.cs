using System.Globalization;
using System.Text.Json.Nodes;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using WebApplication4.Controllers;
using WebApplication4.DTO;

namespace WebApplication4.Swagger;

public class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var parameter = operation.Parameters?.OfType<OpenApiParameter>().SingleOrDefault(
            parameter => parameter.Name == "api-version" && parameter.In == ParameterLocation.Query);
        if (parameter is null) return;

        var metadata = context.ApiDescription.ActionDescriptor.ApiVersionMetadata;
        var isProductList = ProductListSwagger.IsListAction(context.ApiDescription, nameof(ProductsController.GetAll));
        var versions = metadata.Map(ApiVersionMapping.Implicit).DeclaredApiVersions
            .Where(version => isProductList || metadata.IsMappedTo(version));

        parameter.Required = true;
        parameter.Schema = new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Enum = versions.Select(version => (JsonNode)JsonValue.Create(
                version.ToString("F", CultureInfo.InvariantCulture))).ToList(),
        };

        if (!isProductList || operation.Responses is null ||
            !operation.Responses.TryGetValue("200", out var response) || response is not OpenApiResponse success ||
            success.Content is null)
        {
            return;
        }

        success.Description = "В версии 1.0 возвращается массив товаров. В версии 2.0 возвращается объект с товарами и пагинацией.";
        var v2Schema = context.SchemaGenerator.GenerateSchema(typeof(ProductPageV2), context.SchemaRepository);
        foreach (var mediaType in success.Content.Values)
        {
            if (mediaType.Schema is { } v1Schema)
                mediaType.Schema = new OpenApiSchema { OneOf = [v1Schema, v2Schema] };
        }
    }
}
