using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedServiceProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedServiceProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedServiceProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedServiceProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedServiceProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedServiceProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedServiceProxyWithPathError>
{
    public static ConnectCoreV1PostNamespacedServiceProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedServiceProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedServiceProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PostNamespacedServiceProxyWithPathError.Create(response, ct);
}
