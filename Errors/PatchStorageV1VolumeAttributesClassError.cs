using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<PatchStorageV1VolumeAttributesClassError>
{
    public static PatchStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private PatchStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<PatchStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1VolumeAttributesClassError.Create(response, ct);
}
