using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1ResourceClaimForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1ResourceClaimForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1ResourceClaimForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1ResourceClaimForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1ResourceClaimForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1ResourceClaimForAllNamespacesErrorResponse : IErrorResponse<ListResourceV1ResourceClaimForAllNamespacesError>
{
    public static ListResourceV1ResourceClaimForAllNamespacesErrorResponse Instance { get; } = new();

    private ListResourceV1ResourceClaimForAllNamespacesErrorResponse()
    {
    }

    public Task<ListResourceV1ResourceClaimForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListResourceV1ResourceClaimForAllNamespacesError.Create(response, ct);
}
