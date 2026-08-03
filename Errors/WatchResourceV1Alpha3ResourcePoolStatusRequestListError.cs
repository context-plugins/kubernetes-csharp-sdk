using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Alpha3ResourcePoolStatusRequestListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Alpha3ResourcePoolStatusRequestListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Alpha3ResourcePoolStatusRequestListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Alpha3ResourcePoolStatusRequestListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Alpha3ResourcePoolStatusRequestListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Alpha3ResourcePoolStatusRequestListErrorResponse : IErrorResponse<WatchResourceV1Alpha3ResourcePoolStatusRequestListError>
{
    public static WatchResourceV1Alpha3ResourcePoolStatusRequestListErrorResponse Instance { get; } = new();

    private WatchResourceV1Alpha3ResourcePoolStatusRequestListErrorResponse()
    {
    }

    public Task<WatchResourceV1Alpha3ResourcePoolStatusRequestListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1Alpha3ResourcePoolStatusRequestListError.Create(response, ct);
}
