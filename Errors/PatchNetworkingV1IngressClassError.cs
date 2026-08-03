using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchNetworkingV1IngressClassErrorResponse : IErrorResponse<PatchNetworkingV1IngressClassError>
{
    public static PatchNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private PatchNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<PatchNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchNetworkingV1IngressClassError.Create(response, ct);
}
