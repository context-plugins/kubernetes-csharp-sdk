using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1ResourceClaimTemplateForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1ResourceClaimTemplateForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1ResourceClaimTemplateForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1ResourceClaimTemplateForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1ResourceClaimTemplateForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1ResourceClaimTemplateForAllNamespacesErrorResponse : IErrorResponse<ListResourceV1ResourceClaimTemplateForAllNamespacesError>
{
    public static ListResourceV1ResourceClaimTemplateForAllNamespacesErrorResponse Instance { get; } = new();

    private ListResourceV1ResourceClaimTemplateForAllNamespacesErrorResponse()
    {
    }

    public Task<ListResourceV1ResourceClaimTemplateForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListResourceV1ResourceClaimTemplateForAllNamespacesError.Create(response, ct);
}
