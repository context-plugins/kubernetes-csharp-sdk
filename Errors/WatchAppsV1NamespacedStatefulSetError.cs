using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedStatefulSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedStatefulSetErrorResponse : IErrorResponse<WatchAppsV1NamespacedStatefulSetError>
{
    public static WatchAppsV1NamespacedStatefulSetErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedStatefulSetErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedStatefulSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedStatefulSetError.Create(response, ct);
}
