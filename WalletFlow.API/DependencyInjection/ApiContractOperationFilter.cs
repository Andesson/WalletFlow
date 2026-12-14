using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WalletFlow.API.DependencyInjection;

public sealed class ApiContractOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType;
        var allowsAnonymous = HasAttribute<AllowAnonymousAttribute>(method, controller);
        var requiresAuthorization = !allowsAnonymous && HasAttribute<AuthorizeAttribute>(method, controller);

        if (requiresAuthorization)
        {
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    }] = Array.Empty<string>()
                }
            ];
        }

        AddProblemResponse(operation, context, "400", "Dados inválidos.");
        AddProblemResponse(operation, context, "500", "Erro interno do servidor.");

        if (requiresAuthorization || operation.Responses.ContainsKey("401"))
            AddProblemResponse(operation, context, "401", "Autenticação necessária ou inválida.");

        if (CanReturnNotFound(context))
            AddProblemResponse(operation, context, "404", "Recurso não encontrado.");
    }

    private static bool HasAttribute<TAttribute>(MethodInfo method, Type? controller)
        where TAttribute : Attribute =>
        method.IsDefined(typeof(TAttribute), inherit: true) ||
        controller?.IsDefined(typeof(TAttribute), inherit: true) == true;

    private static bool CanReturnNotFound(OperationFilterContext context)
    {
        if (context.ApiDescription.RelativePath?.Contains("{id", StringComparison.OrdinalIgnoreCase) == true)
            return true;

        var controllerName = context.MethodInfo.DeclaringType?.Name;
        return controllerName == "TransactionController" &&
               context.MethodInfo.Name is "Create" or "Update" ||
               controllerName == "UserController" &&
               context.MethodInfo.Name is "GetCurrent" or "UpdateCurrent";
    }

    private static void AddProblemResponse(
        OpenApiOperation operation,
        OperationFilterContext context,
        string statusCode,
        string description)
    {
        if (!operation.Responses.TryGetValue(statusCode, out var response))
        {
            response = new OpenApiResponse { Description = description };
            operation.Responses.Add(statusCode, response);
        }
        else
        {
            response.Description = description;
        }

        response.Content["application/problem+json"] = new OpenApiMediaType
        {
            Schema = context.SchemaGenerator.GenerateSchema(typeof(ProblemDetails), context.SchemaRepository)
        };
    }
}
