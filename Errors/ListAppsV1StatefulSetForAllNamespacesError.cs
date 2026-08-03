using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1StatefulSetForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1StatefulSetForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1StatefulSetForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1StatefulSetForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1StatefulSetForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1StatefulSetForAllNamespacesErrorResponse : IErrorResponse<ListAppsV1StatefulSetForAllNamespacesError>
{
    public static ListAppsV1StatefulSetForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAppsV1StatefulSetForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAppsV1StatefulSetForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1StatefulSetForAllNamespacesError.Create(response, ct);
}
