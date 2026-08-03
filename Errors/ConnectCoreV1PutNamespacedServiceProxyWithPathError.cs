using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PutNamespacedServiceProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PutNamespacedServiceProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PutNamespacedServiceProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PutNamespacedServiceProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PutNamespacedServiceProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PutNamespacedServiceProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PutNamespacedServiceProxyWithPathError>
{
    public static ConnectCoreV1PutNamespacedServiceProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PutNamespacedServiceProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PutNamespacedServiceProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PutNamespacedServiceProxyWithPathError.Create(response, ct);
}
