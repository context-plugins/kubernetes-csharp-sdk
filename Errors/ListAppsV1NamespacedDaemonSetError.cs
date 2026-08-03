using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1NamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1NamespacedDaemonSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1NamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1NamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1NamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1NamespacedDaemonSetErrorResponse : IErrorResponse<ListAppsV1NamespacedDaemonSetError>
{
    public static ListAppsV1NamespacedDaemonSetErrorResponse Instance { get; } = new();

    private ListAppsV1NamespacedDaemonSetErrorResponse()
    {
    }

    public Task<ListAppsV1NamespacedDaemonSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1NamespacedDaemonSetError.Create(response, ct);
}
