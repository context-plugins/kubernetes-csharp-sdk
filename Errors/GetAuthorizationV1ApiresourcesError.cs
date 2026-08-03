using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAuthorizationV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAuthorizationV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAuthorizationV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAuthorizationV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAuthorizationV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAuthorizationV1ApiresourcesErrorResponse : IErrorResponse<GetAuthorizationV1ApiresourcesError>
{
    public static GetAuthorizationV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetAuthorizationV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetAuthorizationV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAuthorizationV1ApiresourcesError.Create(response, ct);
}
