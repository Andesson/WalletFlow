using Microsoft.Extensions.DependencyInjection;
using WalletFlow.Application;

namespace WalletFlow.API.DependencyInjection;

public static class ApiDependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(ApplicationAssemblyMarker).Assembly));
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }
}