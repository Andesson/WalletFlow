using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging.Abstractions;
using WalletFlow.API.Middleware;
using WalletFlow.Domain.Errors;

namespace WalletFlow.UnitTests.Middleware;

public sealed class ProblemDetailsContractTests
{
    [Fact]
    public async Task ArgumentException_ReturnsBadRequestWithValidationCodeAndMessage()
    {
        var context = NewContext();
        var middleware = Middleware(_ => throw new ArgumentException("The amount is malformed."));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal("Dados inválidos", problem.RootElement.GetProperty("title").GetString());
        Assert.Equal("The amount is malformed.", problem.RootElement.GetProperty("detail").GetString());
        Assert.Equal("ValidationError", problem.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task DomainValidationError_ReturnsBadRequestAndPreservesErrorCode()
    {
        var context = NewContext();
        var error = new DomainError.ValidationError("Name is required.");
        var middleware = Middleware(_ => throw new DomainException(error));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal(error.Code, problem.RootElement.GetProperty("code").GetString());
        Assert.Equal(error.Message, problem.RootElement.GetProperty("detail").GetString());
        Assert.Equal(context.TraceIdentifier, problem.RootElement.GetProperty("traceId").GetString());
    }

    [Fact]
    public async Task InvalidCredentials_ReturnsUnauthorizedWithoutChangingDomainCode()
    {
        var context = NewContext();
        var middleware = Middleware(_ => throw new DomainException(AuthErrors.INVALID_CREDENTIALS));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
        Assert.Equal("Auth.InvalidCredentials", problem.RootElement.GetProperty("code").GetString());
        Assert.Equal("E-mail ou senha inválidos.", problem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task UnauthorizedAccess_ReturnsUnauthorizedProblem()
    {
        var context = NewContext();
        var middleware = Middleware(_ => throw new UnauthorizedAccessException("invalid identity"));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
        Assert.Equal("Unauthorized", problem.RootElement.GetProperty("code").GetString());
        Assert.Equal("Usuário autenticado inválido.", problem.RootElement.GetProperty("detail").GetString());
    }

    [Theory]
    [MemberData(nameof(NotFoundAndAuthenticationErrors))]
    public async Task DomainNotFoundAndAuthenticatedUserErrorsPreserveHttpMapping(DomainError error, int status)
    {
        var context = NewContext();
        var middleware = Middleware(_ => throw new DomainException(error));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(status, context.Response.StatusCode);
        Assert.Equal(error.Code, problem.RootElement.GetProperty("code").GetString());
    }

    public static IEnumerable<object[]> NotFoundAndAuthenticationErrors =>
    [
        [FinancialErrors.AccountNotExists, StatusCodes.Status404NotFound],
        [FinancialErrors.AuthenticatedUserRequired, StatusCodes.Status401Unauthorized]
    ];

    [Fact]
    public async Task UnexpectedException_ReturnsGenericProblemWithoutLeakingExceptionMessage()
    {
        var context = NewContext();
        var middleware = Middleware(_ => throw new InvalidOperationException("secret backend detail"));

        await middleware.InvokeAsync(context);

        using var problem = await ReadProblem(context);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal("InternalServerError", problem.RootElement.GetProperty("code").GetString());
        Assert.Equal("Ocorreu um erro inesperado. Tente novamente mais tarde.",
            problem.RootElement.GetProperty("detail").GetString());
        Assert.DoesNotContain("secret backend detail", problem.RootElement.GetRawText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExceptionAfterResponseStarted_IsRethrown()
    {
        var context = NewContext();
        context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());
        RequestDelegate next = _ => throw new InvalidOperationException("response already started");
        var middleware = Middleware(next);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

        Assert.Equal("response already started", exception.Message);
        Assert.True(context.Response.HasStarted);
    }

    private static DefaultHttpContext NewContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/test";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static ExceptionHandlingMiddleware Middleware(RequestDelegate next) =>
        new(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

    private static async Task<JsonDocument> ReadProblem(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonDocument.ParseAsync(context.Response.Body);
    }

    private sealed class StartedResponseFeature : IHttpResponseFeature
    {
        public int StatusCode { get; set; } = StatusCodes.Status200OK;
        public string? ReasonPhrase { get; set; }
        public IHeaderDictionary Headers { get; set; } = new HeaderDictionary();
        public Stream Body { get; set; } = new MemoryStream();
        public bool HasStarted => true;
        public void OnStarting(Func<object, Task> callback, object state) { }
        public void OnCompleted(Func<object, Task> callback, object state) { }
    }
}
