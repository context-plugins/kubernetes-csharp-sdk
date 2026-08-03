using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchLifecycleV1Alpha1EvictionListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchLifecycleV1Alpha1EvictionListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchLifecycleV1Alpha1EvictionListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchLifecycleV1Alpha1EvictionListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchLifecycleV1Alpha1EvictionListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchLifecycleV1Alpha1EvictionListForAllNamespacesErrorResponse : IErrorResponse<WatchLifecycleV1Alpha1EvictionListForAllNamespacesError>
{
    public static WatchLifecycleV1Alpha1EvictionListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchLifecycleV1Alpha1EvictionListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchLifecycleV1Alpha1EvictionListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchLifecycleV1Alpha1EvictionListForAllNamespacesError.Create(response, ct);
}
