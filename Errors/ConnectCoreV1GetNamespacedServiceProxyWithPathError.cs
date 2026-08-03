using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedServiceProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedServiceProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedServiceProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedServiceProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedServiceProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedServiceProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedServiceProxyWithPathError>
{
    public static ConnectCoreV1GetNamespacedServiceProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedServiceProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedServiceProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1GetNamespacedServiceProxyWithPathError.Create(response, ct);
}
