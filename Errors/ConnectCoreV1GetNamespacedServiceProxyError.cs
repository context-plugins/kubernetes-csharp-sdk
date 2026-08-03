using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedServiceProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedServiceProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedServiceProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedServiceProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedServiceProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedServiceProxyErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedServiceProxyError>
{
    public static ConnectCoreV1GetNamespacedServiceProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedServiceProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedServiceProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNamespacedServiceProxyError.Create(response, ct);
}
