using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAuthorizationV1NamespacedLocalSubjectAccessReviewErrorResponse : IErrorResponse<CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError>
{
    public static CreateAuthorizationV1NamespacedLocalSubjectAccessReviewErrorResponse Instance { get; } = new();

    private CreateAuthorizationV1NamespacedLocalSubjectAccessReviewErrorResponse()
    {
    }

    public Task<CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CreateAuthorizationV1NamespacedLocalSubjectAccessReviewError.Create(response, ct);
}
