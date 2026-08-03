using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesErrorResponse : IErrorResponse<WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError>
{
    public static WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchResourceV1Beta2ResourceClaimTemplateListForAllNamespacesError.Create(response, ct);
}
