using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStorageV1CsidriverListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStorageV1CsidriverListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStorageV1CsidriverListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStorageV1CsidriverListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStorageV1CsidriverListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStorageV1CsidriverListErrorResponse : IErrorResponse<WatchStorageV1CsidriverListError>
{
    public static WatchStorageV1CsidriverListErrorResponse Instance { get; } = new();

    private WatchStorageV1CsidriverListErrorResponse()
    {
    }

    public Task<WatchStorageV1CsidriverListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchStorageV1CsidriverListError.Create(response, ct);
}
