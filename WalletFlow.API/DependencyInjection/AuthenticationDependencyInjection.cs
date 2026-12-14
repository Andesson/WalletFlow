using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WalletFlow.Infrastructure.Configuration;

namespace WalletFlow.API.DependencyInjection;

public static class AuthenticationDependencyInjection
{
    public static IServiceCollection AddAuthenticationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Key), "JWT Key is required.")
            .Validate(options => options.Key.Length >= 32, "JWT Key must contain at least 32 characters.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Issuer), "JWT Issuer is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Audience), "JWT Audience is required.")
            .Validate(options => options.ExpiresInMinutes is > 0 and <= 1440, "JWT expiration must be between 1 and 1440 minutes.")
            .ValidateOnStart();

        var jwt = configuration.GetSection(JwtOptions.SectionName);

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwt["Issuer"],
                        ValidAudience = jwt["Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwt["Key"]!))
                    };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsJsonAsync(new { code = "UNAUTHORIZED" });
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}
