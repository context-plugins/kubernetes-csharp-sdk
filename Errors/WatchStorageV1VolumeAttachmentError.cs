using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1VolumeAttachmentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1VolumeAttachmentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1VolumeAttachmentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1VolumeAttachmentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1VolumeAttachmentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1VolumeAttachmentErrorResponse : IErrorResponse<WatchStorageV1VolumeAttachmentError>
{
    public static WatchStorageV1VolumeAttachmentErrorResponse Instance { get; } = new();

    private WatchStorageV1VolumeAttachmentErrorResponse()
    {
    }

    public Task<WatchStorageV1VolumeAttachmentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1VolumeAttachmentError.Create(response, ct);
}
