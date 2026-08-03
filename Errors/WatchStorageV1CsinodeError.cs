using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1CsinodeErrorResponse : IErrorResponse<WatchStorageV1CsinodeError>
{
    public static WatchStorageV1CsinodeErrorResponse Instance { get; } = new();

    private WatchStorageV1CsinodeErrorResponse()
    {
    }

    public Task<WatchStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1CsinodeError.Create(response, ct);
}
