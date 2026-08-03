using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAuthenticationV1TokenReviewError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAuthenticationV1TokenReviewError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAuthenticationV1TokenReviewError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAuthenticationV1TokenReviewError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAuthenticationV1TokenReviewError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAuthenticationV1TokenReviewErrorResponse : IErrorResponse<CreateAuthenticationV1TokenReviewError>
{
    public static CreateAuthenticationV1TokenReviewErrorResponse Instance { get; } = new();

    private CreateAuthenticationV1TokenReviewErrorResponse()
    {
    }

    public Task<CreateAuthenticationV1TokenReviewError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateAuthenticationV1TokenReviewError.Create(response, ct);
}
