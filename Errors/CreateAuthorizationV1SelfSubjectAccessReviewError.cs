using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAuthorizationV1SelfSubjectAccessReviewError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAuthorizationV1SelfSubjectAccessReviewError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAuthorizationV1SelfSubjectAccessReviewError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAuthorizationV1SelfSubjectAccessReviewError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAuthorizationV1SelfSubjectAccessReviewError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAuthorizationV1SelfSubjectAccessReviewErrorResponse : IErrorResponse<CreateAuthorizationV1SelfSubjectAccessReviewError>
{
    public static CreateAuthorizationV1SelfSubjectAccessReviewErrorResponse Instance { get; } = new();

    private CreateAuthorizationV1SelfSubjectAccessReviewErrorResponse()
    {
    }

    public Task<CreateAuthorizationV1SelfSubjectAccessReviewError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateAuthorizationV1SelfSubjectAccessReviewError.Create(response, ct);
}
