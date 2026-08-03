using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1PersistentVolumeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1PersistentVolumeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1PersistentVolumeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1PersistentVolumeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1PersistentVolumeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1PersistentVolumeErrorResponse : IErrorResponse<PatchCoreV1PersistentVolumeError>
{
    public static PatchCoreV1PersistentVolumeErrorResponse Instance { get; } = new();

    private PatchCoreV1PersistentVolumeErrorResponse()
    {
    }

    public Task<PatchCoreV1PersistentVolumeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1PersistentVolumeError.Create(response, ct);
}
