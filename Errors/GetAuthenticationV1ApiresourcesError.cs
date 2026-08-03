using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAuthenticationV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAuthenticationV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAuthenticationV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAuthenticationV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAuthenticationV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAuthenticationV1ApiresourcesErrorResponse : IErrorResponse<GetAuthenticationV1ApiresourcesError>
{
    public static GetAuthenticationV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetAuthenticationV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetAuthenticationV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAuthenticationV1ApiresourcesError.Create(response, ct);
}
