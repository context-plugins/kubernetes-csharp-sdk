using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedReplicaSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedReplicaSetErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedReplicaSetError>
{
    public static ReplaceAppsV1NamespacedReplicaSetErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedReplicaSetErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedReplicaSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceAppsV1NamespacedReplicaSetError.Create(response, ct);
}
