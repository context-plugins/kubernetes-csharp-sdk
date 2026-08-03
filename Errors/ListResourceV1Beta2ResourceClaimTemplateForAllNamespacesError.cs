using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesErrorResponse : IErrorResponse<ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError>
{
    public static ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesErrorResponse Instance { get; } = new();

    private ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesErrorResponse()
    {
    }

    public Task<ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListResourceV1Beta2ResourceClaimTemplateForAllNamespacesError.Create(response, ct);
}
