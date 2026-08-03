using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1IngressClassErrorResponse : IErrorResponse<ReplaceNetworkingV1IngressClassError>
{
    public static ReplaceNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceNetworkingV1IngressClassError.Create(response, ct);
}
