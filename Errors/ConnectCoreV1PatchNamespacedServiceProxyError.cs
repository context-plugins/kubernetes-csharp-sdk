using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PatchNamespacedServiceProxyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PatchNamespacedServiceProxyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PatchNamespacedServiceProxyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PatchNamespacedServiceProxyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PatchNamespacedServiceProxyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PatchNamespacedServiceProxyErrorResponse : IErrorResponse<ConnectCoreV1PatchNamespacedServiceProxyError>
{
    public static ConnectCoreV1PatchNamespacedServiceProxyErrorResponse Instance { get; } = new();

    private ConnectCoreV1PatchNamespacedServiceProxyErrorResponse()
    {
    }

    public Task<ConnectCoreV1PatchNamespacedServiceProxyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PatchNamespacedServiceProxyError.Create(response, ct);
}
