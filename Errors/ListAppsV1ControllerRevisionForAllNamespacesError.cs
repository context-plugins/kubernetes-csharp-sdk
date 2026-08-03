using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1ControllerRevisionForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1ControllerRevisionForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1ControllerRevisionForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1ControllerRevisionForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1ControllerRevisionForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1ControllerRevisionForAllNamespacesErrorResponse : IErrorResponse<ListAppsV1ControllerRevisionForAllNamespacesError>
{
    public static ListAppsV1ControllerRevisionForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAppsV1ControllerRevisionForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAppsV1ControllerRevisionForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListAppsV1ControllerRevisionForAllNamespacesError.Create(response, ct);
}
