using Microsoft.OpenApi.Models;

namespace WalletFlow.API.DependencyInjection;

public static class SwaggerDependencyInjection
{
    public static IServiceCollection AddSwaggerServices(
        this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description =
                        "Informe o token JWT."
                });

            options.OperationFilter<ApiContractOperationFilter>();
        });

        return services;
    }
}