using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using WalletFlow.API.DependencyInjection;

namespace WalletFlow.UnitTests.API;

public sealed class SwaggerContractTests
{
    [Fact]
    public void SwaggerDocumentsPublicAndProtectedRoutesAndProblemDetailsResponses()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddApiServices();
        builder.Services.AddSwaggerServices();

        using var app = builder.Build();
        var document = app.Services.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");

        Assert.Contains("Bearer", document.Components.SecuritySchemes.Keys);
        AssertNoBearerRequirement(document, "/api/v1/users", OperationType.Post);
        AssertNoBearerRequirement(document, "/api/v1/auth/login", OperationType.Post);

        var accountList = document.Paths["/api/v1/accounts"].Operations[OperationType.Get];
        Assert.Contains(accountList.Security, requirement => requirement.ContainsKey(
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }));
        Assert.Contains("application/problem+json", accountList.Responses["401"].Content.Keys);
        Assert.Contains("application/problem+json", accountList.Responses["500"].Content.Keys);

        var login = document.Paths["/api/v1/auth/login"].Operations[OperationType.Post];
        Assert.Contains("application/json", login.Responses["200"].Content.Keys);
        var responseSchema = login.Responses["200"].Content["application/json"].Schema;
        Assert.NotNull(responseSchema.Reference);
        Assert.Contains("accessToken", document.Components.Schemas[responseSchema.Reference.Id].Properties.Keys);

        var userCreation = document.Paths["/api/v1/users"].Operations[OperationType.Post];
        Assert.Contains("application/json", userCreation.Responses["201"].Content.Keys);
        var userResponseSchema = userCreation.Responses["201"].Content["application/json"].Schema;
        Assert.NotNull(userResponseSchema.Reference);
        Assert.Contains("id", document.Components.Schemas[userResponseSchema.Reference.Id].Properties.Keys);
    }

    private static void AssertNoBearerRequirement(
        OpenApiDocument document,
        string path,
        OperationType operationType)
    {
        var operation = document.Paths[path].Operations[operationType];
        Assert.True(operation.Security is null || operation.Security.Count == 0);
    }
}
