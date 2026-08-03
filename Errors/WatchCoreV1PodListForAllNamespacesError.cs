using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1PodListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1PodListForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1PodListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1PodListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1PodListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1PodListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1PodListForAllNamespacesError>
{
    public static WatchCoreV1PodListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1PodListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1PodListForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1PodListForAllNamespacesError.Create(response, ct);
}
