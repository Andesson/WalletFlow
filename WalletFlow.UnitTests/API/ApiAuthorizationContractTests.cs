using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.API.Controllers;
using WalletFlow.API.Controllers.Accounts;
using WalletFlow.API.Controllers.Categories;
using WalletFlow.API.Controllers.Users;

namespace WalletFlow.UnitTests.API;

public sealed class ApiAuthorizationContractTests
{
    [Theory]
    [MemberData(nameof(ProtectedControllers))]
    public void FinancialControllersRequireAuthorization(Type controllerType)
    {
        Assert.NotNull(controllerType.GetCustomAttribute<AuthorizeAttribute>());
        var route = controllerType.GetCustomAttribute<RouteAttribute>()?.Template;
        Assert.True(route == "api/v1" || route?.StartsWith("api/v1/", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void UserProfileEndpointsRequireAuthorizationWhileRegistrationRemainsPublic()
    {
        var controller = typeof(UserController);
        var getCurrent = controller.GetMethod(nameof(UserController.GetCurrent))!;
        var updateCurrent = controller.GetMethod(nameof(UserController.UpdateCurrent))!;
        var create = controller.GetMethod(nameof(UserController.Create))!;

        Assert.NotNull(getCurrent.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(updateCurrent.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Null(create.GetCustomAttribute<AuthorizeAttribute>());
    }

    public static IEnumerable<object[]> ProtectedControllers =>
    [
        [typeof(AccountController)],
        [typeof(CategoryController)],
        [typeof(TransactionController)],
        [typeof(FinancialSummaryController)]
    ];
}
