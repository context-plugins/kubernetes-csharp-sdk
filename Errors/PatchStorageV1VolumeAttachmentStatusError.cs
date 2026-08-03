using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1VolumeAttachmentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1VolumeAttachmentStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1VolumeAttachmentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1VolumeAttachmentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1VolumeAttachmentStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1VolumeAttachmentStatusErrorResponse : IErrorResponse<PatchStorageV1VolumeAttachmentStatusError>
{
    public static PatchStorageV1VolumeAttachmentStatusErrorResponse Instance { get; } = new();

    private PatchStorageV1VolumeAttachmentStatusErrorResponse()
    {
    }

    public Task<PatchStorageV1VolumeAttachmentStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1VolumeAttachmentStatusError.Create(response, ct);
}
