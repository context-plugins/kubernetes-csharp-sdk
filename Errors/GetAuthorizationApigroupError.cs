using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAuthorizationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAuthorizationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAuthorizationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAuthorizationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAuthorizationApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAuthorizationApigroupErrorResponse : IErrorResponse<GetAuthorizationApigroupError>
{
    public static GetAuthorizationApigroupErrorResponse Instance { get; } = new();

    private GetAuthorizationApigroupErrorResponse()
    {
    }

    public Task<GetAuthorizationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAuthorizationApigroupError.Create(response, ct);
}
