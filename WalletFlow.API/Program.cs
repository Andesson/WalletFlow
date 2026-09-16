using WalletFlow.API.DependencyInjection;
using WalletFlow.API.Middleware;
using WalletFlow.Application;
using WalletFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices();

builder.Services.AddAuthenticationServices(
    builder.Configuration);

builder.Services.AddSwaggerServices();

builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServices(
    builder.Configuration);

var app = builder.Build();

app.Services.ApplyDatabaseMigrations();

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

app.Run();