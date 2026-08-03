using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PatchNamespacedServiceProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PatchNamespacedServiceProxyWithPathError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PatchNamespacedServiceProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PatchNamespacedServiceProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PatchNamespacedServiceProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PatchNamespacedServiceProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PatchNamespacedServiceProxyWithPathError>
{
    public static ConnectCoreV1PatchNamespacedServiceProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PatchNamespacedServiceProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PatchNamespacedServiceProxyWithPathError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PatchNamespacedServiceProxyWithPathError.Create(response, ct);
}
