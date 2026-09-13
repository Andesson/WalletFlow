using WalletFlow.API.DependencyInjection;
using WalletFlow.API.Middleware;
using WalletFlow.Application;
using WalletFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices(
    builder.Configuration);
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
var app = builder.Build();

app.Services.ApplyDatabaseMigrations();

// 🔹 Middlewares
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


app.Run();
