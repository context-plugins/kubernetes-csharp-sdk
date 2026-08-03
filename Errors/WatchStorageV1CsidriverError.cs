using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1CsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1CsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1CsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1CsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1CsidriverError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1CsidriverErrorResponse : IErrorResponse<WatchStorageV1CsidriverError>
{
    public static WatchStorageV1CsidriverErrorResponse Instance { get; } = new();

    private WatchStorageV1CsidriverErrorResponse()
    {
    }

    public Task<WatchStorageV1CsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1CsidriverError.Create(response, ct);
}
