using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetRbacAuthorizationV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetRbacAuthorizationV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetRbacAuthorizationV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetRbacAuthorizationV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetRbacAuthorizationV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetRbacAuthorizationV1ApiresourcesErrorResponse : IErrorResponse<GetRbacAuthorizationV1ApiresourcesError>
{
    public static GetRbacAuthorizationV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetRbacAuthorizationV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetRbacAuthorizationV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetRbacAuthorizationV1ApiresourcesError.Create(response, ct);
}
