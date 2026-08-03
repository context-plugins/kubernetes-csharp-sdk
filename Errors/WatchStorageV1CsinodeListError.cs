using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1CsinodeListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1CsinodeListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1CsinodeListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1CsinodeListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1CsinodeListError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1CsinodeListErrorResponse : IErrorResponse<WatchStorageV1CsinodeListError>
{
    public static WatchStorageV1CsinodeListErrorResponse Instance { get; } = new();

    private WatchStorageV1CsinodeListErrorResponse()
    {
    }

    public Task<WatchStorageV1CsinodeListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1CsinodeListError.Create(response, ct);
}
