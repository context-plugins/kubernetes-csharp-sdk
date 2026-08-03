using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAuthorizationV1SubjectAccessReviewError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAuthorizationV1SubjectAccessReviewError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAuthorizationV1SubjectAccessReviewError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAuthorizationV1SubjectAccessReviewError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAuthorizationV1SubjectAccessReviewError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAuthorizationV1SubjectAccessReviewErrorResponse : IErrorResponse<CreateAuthorizationV1SubjectAccessReviewError>
{
    public static CreateAuthorizationV1SubjectAccessReviewErrorResponse Instance { get; } = new();

    private CreateAuthorizationV1SubjectAccessReviewErrorResponse()
    {
    }

    public Task<CreateAuthorizationV1SubjectAccessReviewError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateAuthorizationV1SubjectAccessReviewError.Create(response, ct);
}
