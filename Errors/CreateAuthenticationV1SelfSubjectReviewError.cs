using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAuthenticationV1SelfSubjectReviewError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAuthenticationV1SelfSubjectReviewError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAuthenticationV1SelfSubjectReviewError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAuthenticationV1SelfSubjectReviewError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAuthenticationV1SelfSubjectReviewError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAuthenticationV1SelfSubjectReviewErrorResponse : IErrorResponse<CreateAuthenticationV1SelfSubjectReviewError>
{
    public static CreateAuthenticationV1SelfSubjectReviewErrorResponse Instance { get; } = new();

    private CreateAuthenticationV1SelfSubjectReviewErrorResponse()
    {
    }

    public Task<CreateAuthenticationV1SelfSubjectReviewError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateAuthenticationV1SelfSubjectReviewError.Create(response, ct);
}
