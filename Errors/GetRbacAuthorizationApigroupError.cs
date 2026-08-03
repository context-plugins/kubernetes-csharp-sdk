using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetRbacAuthorizationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetRbacAuthorizationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetRbacAuthorizationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetRbacAuthorizationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetRbacAuthorizationApigroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetRbacAuthorizationApigroupErrorResponse : IErrorResponse<GetRbacAuthorizationApigroupError>
{
    public static GetRbacAuthorizationApigroupErrorResponse Instance { get; } = new();

    private GetRbacAuthorizationApigroupErrorResponse()
    {
    }

    public Task<GetRbacAuthorizationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetRbacAuthorizationApigroupError.Create(response, ct);
}
