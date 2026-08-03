using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1NamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1NamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1NamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1NamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1NamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1NamespacedControllerRevisionErrorResponse : IErrorResponse<ListAppsV1NamespacedControllerRevisionError>
{
    public static ListAppsV1NamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private ListAppsV1NamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<ListAppsV1NamespacedControllerRevisionError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1NamespacedControllerRevisionError.Create(response, ct);
}
