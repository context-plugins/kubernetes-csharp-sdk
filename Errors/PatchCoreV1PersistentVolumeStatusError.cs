using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1PersistentVolumeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1PersistentVolumeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1PersistentVolumeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1PersistentVolumeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1PersistentVolumeStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1PersistentVolumeStatusErrorResponse : IErrorResponse<PatchCoreV1PersistentVolumeStatusError>
{
    public static PatchCoreV1PersistentVolumeStatusErrorResponse Instance { get; } = new();

    private PatchCoreV1PersistentVolumeStatusErrorResponse()
    {
    }

    public Task<PatchCoreV1PersistentVolumeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1PersistentVolumeStatusError.Create(response, ct);
}
