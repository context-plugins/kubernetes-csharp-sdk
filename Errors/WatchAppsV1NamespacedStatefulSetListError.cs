using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1NamespacedStatefulSetListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1NamespacedStatefulSetListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1NamespacedStatefulSetListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1NamespacedStatefulSetListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1NamespacedStatefulSetListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1NamespacedStatefulSetListErrorResponse : IErrorResponse<WatchAppsV1NamespacedStatefulSetListError>
{
    public static WatchAppsV1NamespacedStatefulSetListErrorResponse Instance { get; } = new();

    private WatchAppsV1NamespacedStatefulSetListErrorResponse()
    {
    }

    public Task<WatchAppsV1NamespacedStatefulSetListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchAppsV1NamespacedStatefulSetListError.Create(response, ct);
}
