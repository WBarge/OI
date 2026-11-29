using System.Security.Claims;

namespace OI.Auth.Oidc;

/// <summary>The OI.Auth sign-in cookie: the scheme name, what it holds, and how it is built.</summary>
public static class SessionCookie
{
    /// <summary>The authentication scheme (and cookie) name.</summary>
    public const string SCHEME = "oi.session";

    /// <summary>The claim holding the signed-in user's id.</summary>
    public const string SUBJECT_CLAIM = "sub";

    /// <summary>
    /// The claim holding the id of this browser's sign-in. Every authorization created for a UI during this sign-in
    /// carries it, so signing out revokes this browser's tokens and not the same person's other devices.
    /// </summary>
    public const string SESSION_CLAIM = "sid";

    /// <summary>A new sign-in session for the user.</summary>
    public static ClaimsPrincipal CreatePrincipal(string userId, string sessionId)
    {
        ClaimsIdentity identity = new(
        [
            new Claim(SUBJECT_CLAIM, userId),
            new Claim(SESSION_CLAIM, sessionId),
        ], SCHEME);
        return new ClaimsPrincipal(identity);
    }
}
