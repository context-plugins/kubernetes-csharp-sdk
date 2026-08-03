using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCoordinationV1Alpha2ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCoordinationV1Alpha2ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCoordinationV1Alpha2ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCoordinationV1Alpha2ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCoordinationV1Alpha2ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCoordinationV1Alpha2ApiresourcesErrorResponse : IErrorResponse<GetCoordinationV1Alpha2ApiresourcesError>
{
    public static GetCoordinationV1Alpha2ApiresourcesErrorResponse Instance { get; } = new();

    private GetCoordinationV1Alpha2ApiresourcesErrorResponse()
    {
    }

    public Task<GetCoordinationV1Alpha2ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCoordinationV1Alpha2ApiresourcesError.Create(response, ct);
}
