using Microsoft.Extensions.DependencyInjection;
using WalletFlow.Application.Interfaces;

namespace WalletFlow.API.DependencyInjection;

public static class ApiDependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddControllers().AddApplicationPart(typeof(ApiDependencyInjection).Assembly);
        services.AddEndpointsApiExplorer();

        return services;
    }
}