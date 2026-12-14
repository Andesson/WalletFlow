using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.Domain.Errors;

namespace WalletFlow.API.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception processing {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            await WriteProblemDetailsAsync(context, exception);
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
    {
        var (status, title, detail, code) = exception switch
        {
            DomainException { Error: var error } => MapDomainError(error),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Não autorizado", "Usuário autenticado inválido.", "Unauthorized"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Dados inválidos", exception.Message, "ValidationError"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor", "Ocorreu um erro inesperado. Tente novamente mais tarde.", "InternalServerError")
        };

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{status}", Title = title, Status = status,
            Detail = detail, Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = context.TraceIdentifier;
        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            problem,
            new JsonSerializerOptions(JsonSerializerDefaults.Web),
            context.RequestAborted);
    }

    private static (int, string, string, string) MapDomainError(DomainError error)
    {
        var status = error switch
        {
            DomainError.ValidationError => StatusCodes.Status400BadRequest,
            _ when error.Code == AuthErrors.INVALID_CREDENTIALS.Code => StatusCodes.Status401Unauthorized,
            _ when error.Code == FinancialErrors.AuthenticatedUserRequired.Code => StatusCodes.Status401Unauthorized,
            _ when error.Code.EndsWith(".NotExists", StringComparison.Ordinal) => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status400BadRequest
        };
        var title = status == 401 ? "Não autorizado" : status == 404 ? "Recurso não encontrado" : "Dados inválidos";
        return (status, title, error.Message, error.Code);
    }
}
