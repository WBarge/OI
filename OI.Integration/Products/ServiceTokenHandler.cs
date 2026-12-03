using System.Net.Http.Headers;
using OI.Integration.Notifications;

namespace OI.Integration.Products;

/// <summary>
/// Adds this application's service token (from OI.Auth) to every outgoing request on the client it is attached to.
/// The token itself is cached by <see cref="ServiceTokenProvider"/>, so this does not call OI.Auth on every request.
/// </summary>
public sealed class ServiceTokenHandler(ServiceTokenProvider tokens) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string token = await tokens.GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}