using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using WalletFlow.API.Middleware;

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