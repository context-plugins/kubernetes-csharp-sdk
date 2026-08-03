using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedReplicaSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedReplicaSetScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedReplicaSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedReplicaSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedReplicaSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedReplicaSetScaleErrorResponse : IErrorResponse<PatchAppsV1NamespacedReplicaSetScaleError>
{
    public static PatchAppsV1NamespacedReplicaSetScaleErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedReplicaSetScaleErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedReplicaSetScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedReplicaSetScaleError.Create(response, ct);
}
