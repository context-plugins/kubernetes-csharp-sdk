using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceResourceV1Beta2NamespacedResourceClaimStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceResourceV1Beta2NamespacedResourceClaimStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceResourceV1Beta2NamespacedResourceClaimStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceResourceV1Beta2NamespacedResourceClaimStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceResourceV1Beta2NamespacedResourceClaimStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceResourceV1Beta2NamespacedResourceClaimStatusErrorResponse : IErrorResponse<ReplaceResourceV1Beta2NamespacedResourceClaimStatusError>
{
    public static ReplaceResourceV1Beta2NamespacedResourceClaimStatusErrorResponse Instance { get; } = new();

    private ReplaceResourceV1Beta2NamespacedResourceClaimStatusErrorResponse()
    {
    }

    public Task<ReplaceResourceV1Beta2NamespacedResourceClaimStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceResourceV1Beta2NamespacedResourceClaimStatusError.Create(response, ct);
}
