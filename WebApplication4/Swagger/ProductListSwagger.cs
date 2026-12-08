using Asp.Versioning;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Swashbuckle.AspNetCore.SwaggerGen;
using WebApplication4.Controllers;

namespace WebApplication4.Swagger;

internal static class ProductListSwagger
{
    public static bool IsListAction(ApiDescription description, string methodName) =>
        description.HttpMethod == "GET" &&
        string.Equals(description.RelativePath, "api/products", StringComparison.OrdinalIgnoreCase) &&
        description.ActionDescriptor is ControllerActionDescriptor action &&
        action.ControllerTypeInfo.AsType() == typeof(ProductsController) &&
        action.MethodInfo.Name == methodName;

    public static ApiDescription ResolveConflict(IEnumerable<ApiDescription> descriptions)
    {
        var actions = descriptions.ToArray();
        if (actions.Length == 2)
        {
            var v1 = actions.SingleOrDefault(action =>
                action.ApiVersion == new ApiVersion(1, 0) &&
                IsListAction(action, nameof(ProductsController.GetAll)));
            if (v1 is not null && actions.Any(action =>
                action.ApiVersion == new ApiVersion(2, 0) &&
                IsListAction(action, nameof(ProductsController.GetAllV2))))
            {
                return v1;
            }
        }

        throw new SwaggerGeneratorException("Conflicting method/path combination: " +
            string.Join(", ", actions.Select(action => action.ActionDescriptor.DisplayName)));
    }
}
