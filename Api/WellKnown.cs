using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core;
using Kubernetes.Core.Exceptions;
using Kubernetes.Core.Request;
using Kubernetes.Core.Response;
using Kubernetes.Errors;

namespace Kubernetes.Api;

public sealed class WellKnown
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WellKnown(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// get service account issuer OpenID configuration, also known as the 'OIDC discovery doc'
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetServiceAccountIssuerOpenIdconfigurationError"/> when the server returns an error response.</exception>
    public Task<string> GetServiceAccountIssuerOpenIdconfiguration(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/.well-known/openid-configuration/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            GetServiceAccountIssuerOpenIdconfigurationErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
