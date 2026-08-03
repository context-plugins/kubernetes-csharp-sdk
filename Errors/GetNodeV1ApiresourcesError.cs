using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetNodeV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetNodeV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetNodeV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetNodeV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetNodeV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetNodeV1ApiresourcesErrorResponse : IErrorResponse<GetNodeV1ApiresourcesError>
{
    public static GetNodeV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetNodeV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetNodeV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetNodeV1ApiresourcesError.Create(response, ct);
}
