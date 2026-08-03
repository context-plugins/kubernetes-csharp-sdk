using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1DaemonSetForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1DaemonSetForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1DaemonSetForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1DaemonSetForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1DaemonSetForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1DaemonSetForAllNamespacesErrorResponse : IErrorResponse<ListAppsV1DaemonSetForAllNamespacesError>
{
    public static ListAppsV1DaemonSetForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAppsV1DaemonSetForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAppsV1DaemonSetForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1DaemonSetForAllNamespacesError.Create(response, ct);
}
