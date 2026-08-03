using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesErrorResponse : IErrorResponse<WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError>
{
    public static WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchCoordinationV1Beta1LeaseCandidateListForAllNamespacesError.Create(response, ct);
}
