using Microsoft.AspNetCore.Builder;
using WalletFlow.Infrastructure;
using WalletFlow.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// 🔹 Adiciona serviços das camadas (Application, Infra, etc)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddControllers();

// 🔹 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

app.Services.ApplyDatabaseMigrations();

// 🔹 Middlewares
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


app.Run();

