using Microsoft.AspNetCore.Authorization;

namespace OI.Integration.Security;

public static class ManagerPolicy
{
    /// <summary>
    /// Policy name for the administration endpoints: a signed-in user (not another application) who holds the Admin role.
    /// Put it on a controller with [Authorize(Policy = AdminPolicy.Name)].
    /// </summary>
    public const string NAME = "Manager";

    /// <summary>
    /// 
    /// </summary>
    public const string MANAGER_ROLE = "Manager";

    /// <summary>Registers the policy. Passed to AddOiAuthorization in Program.cs.</summary>
    public static void Configure(AuthorizationOptions options) =>
        options.AddPolicy(NAME, policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim(OiAuthSetup.TOKEN_USE_CLAIM, OiAuthSetup.USER_TOKEN)
            .RequireRole(MANAGER_ROLE));
}