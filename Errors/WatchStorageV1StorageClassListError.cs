using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1StorageClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1StorageClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1StorageClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1StorageClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1StorageClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1StorageClassListErrorResponse : IErrorResponse<WatchStorageV1StorageClassListError>
{
    public static WatchStorageV1StorageClassListErrorResponse Instance { get; } = new();

    private WatchStorageV1StorageClassListErrorResponse()
    {
    }

    public Task<WatchStorageV1StorageClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1StorageClassListError.Create(response, ct);
}
