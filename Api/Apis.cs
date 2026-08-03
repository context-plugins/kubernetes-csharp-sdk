using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core;
using Kubernetes.Core.Exceptions;
using Kubernetes.Core.Request;
using Kubernetes.Core.Response;
using Kubernetes.Errors;
using Kubernetes.Models;

namespace Kubernetes.Api;

public sealed class Apis
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Apis(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// get available API versions
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IoK8SApimachineryPkgApisMetaV1ApigroupList"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetApiversionsError"/> when the server returns an error response.</exception>
    public Task<IoK8SApimachineryPkgApisMetaV1ApigroupList> GetApiversions(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/apis/"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IoK8SApimachineryPkgApisMetaV1ApigroupList>(),
            GetApiversionsErrorResponse.Instance,
            [_auth.BearerToken],
            requestOptions,
            ct);
}
