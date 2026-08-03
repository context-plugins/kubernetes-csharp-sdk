using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1ResourceClaimListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1ResourceClaimListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1ResourceClaimListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1ResourceClaimListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1ResourceClaimListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1ResourceClaimListForAllNamespacesErrorResponse : IErrorResponse<WatchResourceV1ResourceClaimListForAllNamespacesError>
{
    public static WatchResourceV1ResourceClaimListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchResourceV1ResourceClaimListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchResourceV1ResourceClaimListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1ResourceClaimListForAllNamespacesError.Create(response, ct);
}
