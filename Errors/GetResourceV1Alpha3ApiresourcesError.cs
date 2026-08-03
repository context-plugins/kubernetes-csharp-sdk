using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetResourceV1Alpha3ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetResourceV1Alpha3ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetResourceV1Alpha3ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetResourceV1Alpha3ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetResourceV1Alpha3ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetResourceV1Alpha3ApiresourcesErrorResponse : IErrorResponse<GetResourceV1Alpha3ApiresourcesError>
{
    public static GetResourceV1Alpha3ApiresourcesErrorResponse Instance { get; } = new();

    private GetResourceV1Alpha3ApiresourcesErrorResponse()
    {
    }

    public Task<GetResourceV1Alpha3ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetResourceV1Alpha3ApiresourcesError.Create(response, ct);
}
