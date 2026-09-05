using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using WalletFlow.Application.Services.Transactions;
using WalletFlow.Application.Validators;
using WalletFlow.Application.Interfaces;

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
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<TransactionValidator>();

            return services;
        }
    }
}
