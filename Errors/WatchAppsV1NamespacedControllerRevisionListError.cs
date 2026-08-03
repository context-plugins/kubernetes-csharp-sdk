using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedControllerRevisionListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedControllerRevisionListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedControllerRevisionListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedControllerRevisionListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedControllerRevisionListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedControllerRevisionListErrorResponse : IErrorResponse<WatchAppsV1NamespacedControllerRevisionListError>
{
    public static WatchAppsV1NamespacedControllerRevisionListErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedControllerRevisionListErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedControllerRevisionListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAppsV1NamespacedControllerRevisionListError.Create(response, ct);
}
