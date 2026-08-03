using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1VolumeAttachmentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1VolumeAttachmentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1VolumeAttachmentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1VolumeAttachmentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1VolumeAttachmentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1VolumeAttachmentErrorResponse : IErrorResponse<DeleteStorageV1VolumeAttachmentError>
{
    public static DeleteStorageV1VolumeAttachmentErrorResponse Instance { get; } = new();

    private DeleteStorageV1VolumeAttachmentErrorResponse()
    {
    }

    public Task<DeleteStorageV1VolumeAttachmentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1VolumeAttachmentError.Create(response, ct);
}
