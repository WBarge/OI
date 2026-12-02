namespace OI.Glue.Models.Auth;

public sealed record AdminRole(string Name, bool IsBuiltIn, int UserCount);
