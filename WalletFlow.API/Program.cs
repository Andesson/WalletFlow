using System.Diagnostics.CodeAnalysis;
using WalletFlow.API.DependencyInjection;
using WalletFlow.API.Middleware;
using WalletFlow.Application;
using WalletFlow.Infrastructure;

public partial class Program
{
    [ExcludeFromCodeCoverage]
    public static void Main(string[] args) =>
        CreateApplication(args, services => services.ApplyDatabaseMigrations()).Run();

    public static WebApplication CreateApplication(string[] args, Action<IServiceProvider> applyDatabaseMigrations)
    {
        ArgumentNullException.ThrowIfNull(applyDatabaseMigrations);
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddApiServices();
        builder.Services.AddAuthenticationServices(builder.Configuration);
        builder.Services.AddSwaggerServices();
        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(builder.Configuration);

        var app = builder.Build();
        applyDatabaseMigrations(app.Services);

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}