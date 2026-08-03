using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1NamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1NamespacedStatefulSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1NamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1NamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1NamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1NamespacedStatefulSetErrorResponse : IErrorResponse<ListAppsV1NamespacedStatefulSetError>
{
    public static ListAppsV1NamespacedStatefulSetErrorResponse Instance { get; } = new();

    private ListAppsV1NamespacedStatefulSetErrorResponse()
    {
    }

    public Task<ListAppsV1NamespacedStatefulSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1NamespacedStatefulSetError.Create(response, ct);
}
