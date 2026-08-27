using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using WalletFlow.Infrastructure;
using WalletFlow.Infrastructure.Persistence.DbContext;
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

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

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

