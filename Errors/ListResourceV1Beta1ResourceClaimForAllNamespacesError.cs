using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1Beta1ResourceClaimForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1Beta1ResourceClaimForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1Beta1ResourceClaimForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1Beta1ResourceClaimForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1Beta1ResourceClaimForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1Beta1ResourceClaimForAllNamespacesErrorResponse : IErrorResponse<ListResourceV1Beta1ResourceClaimForAllNamespacesError>
{
    public static ListResourceV1Beta1ResourceClaimForAllNamespacesErrorResponse Instance { get; } = new();

    private ListResourceV1Beta1ResourceClaimForAllNamespacesErrorResponse()
    {
    }

    public Task<ListResourceV1Beta1ResourceClaimForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListResourceV1Beta1ResourceClaimForAllNamespacesError.Create(response, ct);
}
