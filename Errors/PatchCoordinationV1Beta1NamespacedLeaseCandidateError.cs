using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoordinationV1Beta1NamespacedLeaseCandidateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoordinationV1Beta1NamespacedLeaseCandidateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoordinationV1Beta1NamespacedLeaseCandidateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoordinationV1Beta1NamespacedLeaseCandidateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoordinationV1Beta1NamespacedLeaseCandidateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse : IErrorResponse<PatchCoordinationV1Beta1NamespacedLeaseCandidateError>
{
    public static PatchCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse Instance { get; } = new();

    private PatchCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse()
    {
    }

    public Task<PatchCoordinationV1Beta1NamespacedLeaseCandidateError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoordinationV1Beta1NamespacedLeaseCandidateError.Create(response, ct);
}
