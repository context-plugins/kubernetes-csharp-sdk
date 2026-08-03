using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoordinationV1Beta1NamespacedLeaseCandidateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoordinationV1Beta1NamespacedLeaseCandidateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoordinationV1Beta1NamespacedLeaseCandidateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoordinationV1Beta1NamespacedLeaseCandidateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoordinationV1Beta1NamespacedLeaseCandidateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse : IErrorResponse<CreateCoordinationV1Beta1NamespacedLeaseCandidateError>
{
    public static CreateCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse Instance { get; } = new();

    private CreateCoordinationV1Beta1NamespacedLeaseCandidateErrorResponse()
    {
    }

    public Task<CreateCoordinationV1Beta1NamespacedLeaseCandidateError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCoordinationV1Beta1NamespacedLeaseCandidateError.Create(response, ct);
}
