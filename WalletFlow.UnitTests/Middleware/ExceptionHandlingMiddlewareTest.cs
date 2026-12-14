using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using WalletFlow.API.Middleware;
using WalletFlow.Domain.Errors;

namespace WalletFlow.UnitTests.Middleware;

public class ExceptionHandlingMiddlewareTest
{
    [Fact]
    public async Task Should_Return_500_When_Unhandled_Exception_Occurs()
    {
        var context = new DefaultHttpContext();

        RequestDelegate next = _ =>
            throw new Exception("Erro inesperado");

        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);
    }

    [Fact]
    public async Task Should_Preserve_DomainErrorCode_In_ProblemDetails()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/accounts/00000000-0000-0000-0000-000000000001";
        context.Response.Body = new MemoryStream();
        RequestDelegate next = _ => throw new DomainException(FinancialErrors.AccountNotExists);
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);
        context.Response.Body.Position = 0;
        using var problem = await JsonDocument.ParseAsync(context.Response.Body);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        Assert.Equal("Account.NotExists", problem.RootElement.GetProperty("code").GetString());
        Assert.Equal(context.Request.Path, problem.RootElement.GetProperty("instance").GetString());
    }

    [Fact]
    public async Task Should_MapMissingAuthenticatedIdentityToUnauthorized()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        RequestDelegate next = _ => throw new UnauthorizedAccessException("missing identity");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task Should_Call_Next()
    {
        var context = new DefaultHttpContext();

        var nextCalled = false;

        RequestDelegate next = _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        };

        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Should_Not_Change_StatusCode_When_No_Exception_Occurs()
    {
        var context = new DefaultHttpContext();

        RequestDelegate next = _ =>
            Task.CompletedTask;

        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(
            StatusCodes.Status200OK,
            context.Response.StatusCode);
    }
}