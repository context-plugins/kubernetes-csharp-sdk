using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedReplicaSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedReplicaSetScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedReplicaSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedReplicaSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedReplicaSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedReplicaSetScaleErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedReplicaSetScaleError>
{
    public static ReplaceAppsV1NamespacedReplicaSetScaleErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedReplicaSetScaleErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedReplicaSetScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceAppsV1NamespacedReplicaSetScaleError.Create(response, ct);
}
