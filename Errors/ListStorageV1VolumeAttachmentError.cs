using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1VolumeAttachmentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1VolumeAttachmentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1VolumeAttachmentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1VolumeAttachmentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1VolumeAttachmentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1VolumeAttachmentErrorResponse : IErrorResponse<ListStorageV1VolumeAttachmentError>
{
    public static ListStorageV1VolumeAttachmentErrorResponse Instance { get; } = new();

    private ListStorageV1VolumeAttachmentErrorResponse()
    {
    }

    public Task<ListStorageV1VolumeAttachmentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListStorageV1VolumeAttachmentError.Create(response, ct);
}
