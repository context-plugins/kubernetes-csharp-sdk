using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PutNamespacedServiceProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PutNamespacedServiceProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PutNamespacedServiceProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PutNamespacedServiceProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PutNamespacedServiceProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PutNamespacedServiceProxyErrorResponse : IErrorResponse<ConnectCoreV1PutNamespacedServiceProxyError>
{
    public static ConnectCoreV1PutNamespacedServiceProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PutNamespacedServiceProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PutNamespacedServiceProxyError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PutNamespacedServiceProxyError.Create(response, ct);
}
