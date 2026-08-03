using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<WatchStorageV1VolumeAttributesClassError>
{
    public static WatchStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private WatchStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<WatchStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1VolumeAttributesClassError.Create(response, ct);
}
