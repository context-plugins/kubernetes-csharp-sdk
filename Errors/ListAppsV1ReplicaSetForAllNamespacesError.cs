using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1ReplicaSetForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1ReplicaSetForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1ReplicaSetForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1ReplicaSetForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1ReplicaSetForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1ReplicaSetForAllNamespacesErrorResponse : IErrorResponse<ListAppsV1ReplicaSetForAllNamespacesError>
{
    public static ListAppsV1ReplicaSetForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAppsV1ReplicaSetForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAppsV1ReplicaSetForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1ReplicaSetForAllNamespacesError.Create(response, ct);
}
