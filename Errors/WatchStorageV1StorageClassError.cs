using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1StorageClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1StorageClassErrorResponse : IErrorResponse<WatchStorageV1StorageClassError>
{
    public static WatchStorageV1StorageClassErrorResponse Instance { get; } = new();

    private WatchStorageV1StorageClassErrorResponse()
    {
    }

    public Task<WatchStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1StorageClassError.Create(response, ct);
}
