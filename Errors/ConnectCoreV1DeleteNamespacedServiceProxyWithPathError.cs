using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1DeleteNamespacedServiceProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1DeleteNamespacedServiceProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1DeleteNamespacedServiceProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1DeleteNamespacedServiceProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1DeleteNamespacedServiceProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1DeleteNamespacedServiceProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1DeleteNamespacedServiceProxyWithPathError>
{
    public static ConnectCoreV1DeleteNamespacedServiceProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1DeleteNamespacedServiceProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1DeleteNamespacedServiceProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1DeleteNamespacedServiceProxyWithPathError.Create(response, ct);
}
