using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedEventListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedEventListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedEventListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedEventListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedEventListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedEventListErrorResponse : IErrorResponse<WatchCoreV1NamespacedEventListError>
{
    public static WatchCoreV1NamespacedEventListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedEventListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedEventListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedEventListError.Create(response, ct);
}
