using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta1NamespacedResourceClaimTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta1NamespacedResourceClaimTemplateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta1NamespacedResourceClaimTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta1NamespacedResourceClaimTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta1NamespacedResourceClaimTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta1NamespacedResourceClaimTemplateErrorResponse : IErrorResponse<WatchResourceV1Beta1NamespacedResourceClaimTemplateError>
{
    public static WatchResourceV1Beta1NamespacedResourceClaimTemplateErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta1NamespacedResourceClaimTemplateErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta1NamespacedResourceClaimTemplateError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchResourceV1Beta1NamespacedResourceClaimTemplateError.Create(response, ct);
}
