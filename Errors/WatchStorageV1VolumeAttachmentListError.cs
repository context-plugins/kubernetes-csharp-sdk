using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1VolumeAttachmentListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1VolumeAttachmentListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1VolumeAttachmentListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1VolumeAttachmentListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1VolumeAttachmentListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1VolumeAttachmentListErrorResponse : IErrorResponse<WatchStorageV1VolumeAttachmentListError>
{
    public static WatchStorageV1VolumeAttachmentListErrorResponse Instance { get; } = new();

    private WatchStorageV1VolumeAttachmentListErrorResponse()
    {
    }

    public Task<WatchStorageV1VolumeAttachmentListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1VolumeAttachmentListError.Create(response, ct);
}
