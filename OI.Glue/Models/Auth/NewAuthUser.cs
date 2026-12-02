namespace OI.Glue.Models.Auth;

public sealed record NewAuthUser(string Email, string DisplayName, string PasswordHash);
