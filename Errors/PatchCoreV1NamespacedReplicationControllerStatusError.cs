using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedReplicationControllerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedReplicationControllerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedReplicationControllerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedReplicationControllerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedReplicationControllerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedReplicationControllerStatusErrorResponse : IErrorResponse<PatchCoreV1NamespacedReplicationControllerStatusError>
{
    public static PatchCoreV1NamespacedReplicationControllerStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedReplicationControllerStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedReplicationControllerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoreV1NamespacedReplicationControllerStatusError.Create(response, ct);
}
