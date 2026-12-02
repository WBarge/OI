namespace OI.Glue.Models.Auth;

public sealed record NewAdminUser(
    string Email,
    string DisplayName,
    string Password,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Groups);
