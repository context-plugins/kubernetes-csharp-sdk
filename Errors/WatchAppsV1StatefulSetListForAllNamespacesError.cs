using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1StatefulSetListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1StatefulSetListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1StatefulSetListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1StatefulSetListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1StatefulSetListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1StatefulSetListForAllNamespacesErrorResponse : IErrorResponse<WatchAppsV1StatefulSetListForAllNamespacesError>
{
    public static WatchAppsV1StatefulSetListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAppsV1StatefulSetListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAppsV1StatefulSetListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAppsV1StatefulSetListForAllNamespacesError.Create(response, ct);
}
