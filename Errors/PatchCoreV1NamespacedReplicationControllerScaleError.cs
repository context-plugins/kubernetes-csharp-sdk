using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedReplicationControllerScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedReplicationControllerScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedReplicationControllerScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedReplicationControllerScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedReplicationControllerScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedReplicationControllerScaleErrorResponse : IErrorResponse<PatchCoreV1NamespacedReplicationControllerScaleError>
{
    public static PatchCoreV1NamespacedReplicationControllerScaleErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedReplicationControllerScaleErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedReplicationControllerScaleError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoreV1NamespacedReplicationControllerScaleError.Create(response, ct);
}
