using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesErrorResponse : IErrorResponse<WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError>
{
    public static WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchCoordinationV1Alpha2LeaseCandidateListForAllNamespacesError.Create(response, ct);
}
