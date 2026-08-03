using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadNetworkingV1IngressClassErrorResponse : IErrorResponse<ReadNetworkingV1IngressClassError>
{
    public static ReadNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private ReadNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<ReadNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadNetworkingV1IngressClassError.Create(response, ct);
}
