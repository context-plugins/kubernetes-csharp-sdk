using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<PatchNetworkingV1NamespacedIngressError>
{
    public static PatchNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private PatchNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<PatchNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchNetworkingV1NamespacedIngressError.Create(response, ct);
}
