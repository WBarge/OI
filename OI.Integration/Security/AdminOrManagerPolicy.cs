using Microsoft.AspNetCore.Authorization;

namespace OI.Integration.Security;

public static class AdminOrManagerPolicy
{
    public const string NAME = "AdminOrManager";

    public static void Configure(AuthorizationOptions options) =>
        options.AddPolicy(NAME, policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim(OiAuthSetup.TOKEN_USE_CLAIM, OiAuthSetup.USER_TOKEN)
            .RequireRole(AdminPolicy.ADMIN_ROLE, ManagerPolicy.MANAGER_ROLE));   // RequireRole(params) = OR
}