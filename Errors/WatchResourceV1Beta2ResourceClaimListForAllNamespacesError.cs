using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta2ResourceClaimListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta2ResourceClaimListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta2ResourceClaimListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta2ResourceClaimListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta2ResourceClaimListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta2ResourceClaimListForAllNamespacesErrorResponse : IErrorResponse<WatchResourceV1Beta2ResourceClaimListForAllNamespacesError>
{
    public static WatchResourceV1Beta2ResourceClaimListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta2ResourceClaimListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta2ResourceClaimListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchResourceV1Beta2ResourceClaimListForAllNamespacesError.Create(response, ct);
}
