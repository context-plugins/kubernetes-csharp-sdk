using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesErrorResponse : IErrorResponse<ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError>
{
    public static ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListCoordinationV1Alpha2LeaseCandidateForAllNamespacesError.Create(response, ct);
}
