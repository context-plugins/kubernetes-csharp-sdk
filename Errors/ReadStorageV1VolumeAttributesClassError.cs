using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<ReadStorageV1VolumeAttributesClassError>
{
    public static ReadStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private ReadStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<ReadStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadStorageV1VolumeAttributesClassError.Create(response, ct);
}
