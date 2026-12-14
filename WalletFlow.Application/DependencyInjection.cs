using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace WalletFlow.Application
{
    public sealed class ApplicationAssemblyMarker
    {
    }

    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            services.AddMediatR(configuration =>
                configuration.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));
            return services;
        }
    }
}
