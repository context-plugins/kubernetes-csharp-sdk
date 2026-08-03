using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1Beta1NamespacedLeaseCandidateListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1Beta1NamespacedLeaseCandidateListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1Beta1NamespacedLeaseCandidateListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1Beta1NamespacedLeaseCandidateListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1Beta1NamespacedLeaseCandidateListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1Beta1NamespacedLeaseCandidateListErrorResponse : IErrorResponse<WatchCoordinationV1Beta1NamespacedLeaseCandidateListError>
{
    public static WatchCoordinationV1Beta1NamespacedLeaseCandidateListErrorResponse Instance { get; } = new();

    private WatchCoordinationV1Beta1NamespacedLeaseCandidateListErrorResponse()
    {
    }

    public Task<WatchCoordinationV1Beta1NamespacedLeaseCandidateListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoordinationV1Beta1NamespacedLeaseCandidateListError.Create(response, ct);
}
