using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1VolumeAttachmentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1VolumeAttachmentStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1VolumeAttachmentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1VolumeAttachmentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1VolumeAttachmentStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1VolumeAttachmentStatusErrorResponse : IErrorResponse<ReplaceStorageV1VolumeAttachmentStatusError>
{
    public static ReplaceStorageV1VolumeAttachmentStatusErrorResponse Instance { get; } = new();

    private ReplaceStorageV1VolumeAttachmentStatusErrorResponse()
    {
    }

    public Task<ReplaceStorageV1VolumeAttachmentStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceStorageV1VolumeAttachmentStatusError.Create(response, ct);
}
