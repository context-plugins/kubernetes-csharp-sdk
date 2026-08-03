using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCoreV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCoreV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCoreV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCoreV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCoreV1ApiresourcesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCoreV1ApiresourcesErrorResponse : IErrorResponse<GetCoreV1ApiresourcesError>
{
    public static GetCoreV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetCoreV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetCoreV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCoreV1ApiresourcesError.Create(response, ct);
}
