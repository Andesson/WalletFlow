using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using WalletFlow.API.DependencyInjection;
using WalletFlow.Application;
using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure;
using WalletFlow.Infrastructure.Persistence.DbContext;
using WalletFlow.Infrastructure.Persistence.Repositories;
using WalletFlow.Infrastructure.Persistence.Repositories.Authentication;

namespace WalletFlow.UnitTests.DependencyInjection;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void ApplicationAndInfrastructureHandlersResolveWithValidatedScopes()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = Environments.Development
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=localhost;Database=WalletFlow;User=walletflow;Password=test-only",
            ["Jwt:Key"] = "test-signing-key-with-at-least-32-characters",
            ["Jwt:Issuer"] = "WalletFlow.Tests",
            ["Jwt:Audience"] = "WalletFlow.Tests"
        });
        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });
        builder.Services.AddApiServices();
        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddAuthenticationServices(builder.Configuration);

        using var app = builder.Build();
        using var scope = app.Services.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        var handlerTypes = typeof(ApplicationAssemblyMarker).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .SelectMany(type => type.GetInterfaces())
            .Where(type => type.IsGenericType &&
                (type.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) ||
                 type.GetGenericTypeDefinition() == typeof(IRequestHandler<>)))
            .Distinct()
            .ToArray();

        Assert.NotEmpty(handlerTypes);
        foreach (var handlerType in handlerTypes)
            Assert.NotNull(serviceProvider.GetRequiredService(handlerType));

        Assert.IsType<AppDbContext>(serviceProvider.GetRequiredService<AppDbContext>());
        Assert.IsType<UnitOfWork>(serviceProvider.GetRequiredService<IUnitOfWork>());
        Assert.IsType<Repository<object>>(serviceProvider.GetRequiredService<IRepository<object>>());
        Assert.IsType<AccountRepository>(serviceProvider.GetRequiredService<IAccountRepository>());
        Assert.IsType<CategoryRepository>(serviceProvider.GetRequiredService<ICategoryRepository>());
        Assert.IsType<TransactionRepository>(serviceProvider.GetRequiredService<ITransactionRepository>());
        Assert.IsType<TransactionGroupRepository>(serviceProvider.GetRequiredService<ITransactionGroupRepository>());
        Assert.IsType<UserRepository>(serviceProvider.GetRequiredService<IUserRepository>());
        Assert.IsType<PasswordHasher>(serviceProvider.GetRequiredService<IPasswordHasher>());
        Assert.IsType<JwtTokenService>(serviceProvider.GetRequiredService<ITokenService>());
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(AppDbContext)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(IUnitOfWork)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(IAccountRepository)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(ICategoryRepository)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(ITransactionRepository)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, builder.Services.Single(descriptor => descriptor.ServiceType == typeof(IUserRepository)).Lifetime);

        var jwtOptions = serviceProvider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme).TokenValidationParameters;
        Assert.True(jwtOptions.ValidateIssuer);
        Assert.True(jwtOptions.ValidateAudience);
        Assert.True(jwtOptions.ValidateLifetime);
        Assert.True(jwtOptions.ValidateIssuerSigningKey);

        var routeTemplates = serviceProvider.GetRequiredService<IActionDescriptorCollectionProvider>()
            .ActionDescriptors.Items
            .SelectMany(descriptor => descriptor.AttributeRouteInfo is null
                ? []
                : new[] { descriptor.AttributeRouteInfo.Template })
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.Contains("api/v1/accounts", routeTemplates);
        Assert.Contains("api/v1/categories", routeTemplates);
        Assert.Contains("api/v1/transactions", routeTemplates);
        Assert.Contains("api/v1/transaction-groups", routeTemplates);
        Assert.Contains("api/v1/financial-summary", routeTemplates);
        Assert.Contains("api/v1/dashboard", routeTemplates);
    }
}
