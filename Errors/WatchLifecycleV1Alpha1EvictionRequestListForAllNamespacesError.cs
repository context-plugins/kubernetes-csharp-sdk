using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesErrorResponse : IErrorResponse<WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError>
{
    public static WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchLifecycleV1Alpha1EvictionRequestListForAllNamespacesError.Create(response, ct);
}
