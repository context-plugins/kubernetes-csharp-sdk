using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoordinationV1Alpha2NamespacedLeaseCandidateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoordinationV1Alpha2NamespacedLeaseCandidateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoordinationV1Alpha2NamespacedLeaseCandidateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoordinationV1Alpha2NamespacedLeaseCandidateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoordinationV1Alpha2NamespacedLeaseCandidateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoordinationV1Alpha2NamespacedLeaseCandidateErrorResponse : IErrorResponse<CreateCoordinationV1Alpha2NamespacedLeaseCandidateError>
{
    public static CreateCoordinationV1Alpha2NamespacedLeaseCandidateErrorResponse Instance { get; } = new();

    private CreateCoordinationV1Alpha2NamespacedLeaseCandidateErrorResponse()
    {
    }

    public Task<CreateCoordinationV1Alpha2NamespacedLeaseCandidateError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCoordinationV1Alpha2NamespacedLeaseCandidateError.Create(response, ct);
}
