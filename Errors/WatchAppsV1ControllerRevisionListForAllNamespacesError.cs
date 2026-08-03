using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchAppsV1ControllerRevisionListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchAppsV1ControllerRevisionListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchAppsV1ControllerRevisionListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchAppsV1ControllerRevisionListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchAppsV1ControllerRevisionListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchAppsV1ControllerRevisionListForAllNamespacesErrorResponse : IErrorResponse<WatchAppsV1ControllerRevisionListForAllNamespacesError>
{
    public static WatchAppsV1ControllerRevisionListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchAppsV1ControllerRevisionListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchAppsV1ControllerRevisionListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchAppsV1ControllerRevisionListForAllNamespacesError.Create(response, ct);
}
