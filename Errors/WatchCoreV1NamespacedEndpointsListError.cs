using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedEndpointsListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedEndpointsListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedEndpointsListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedEndpointsListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedEndpointsListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedEndpointsListErrorResponse : IErrorResponse<WatchCoreV1NamespacedEndpointsListError>
{
    public static WatchCoreV1NamespacedEndpointsListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedEndpointsListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedEndpointsListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedEndpointsListError.Create(response, ct);
}
