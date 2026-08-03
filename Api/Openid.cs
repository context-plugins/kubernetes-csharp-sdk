using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core;
using Kubernetes.Core.Exceptions;
using Kubernetes.Core.Request;
using Kubernetes.Core.Response;
using Kubernetes.Errors;

namespace Kubernetes.Api;

public sealed class Openid
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Openid(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// get service account issuer OpenID JSON Web Key Set (contains public token verification keys)
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetServiceAccountIssuerOpenIdkeysetError"/> when the server returns an error response.</exception>
    public Task GetServiceAccountIssuerOpenIdkeyset(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/openid/v1/jwks/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetServiceAccountIssuerOpenIdkeysetErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
