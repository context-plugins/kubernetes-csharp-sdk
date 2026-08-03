using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchNetworkingV1NamespacedIngressStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchNetworkingV1NamespacedIngressStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchNetworkingV1NamespacedIngressStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchNetworkingV1NamespacedIngressStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchNetworkingV1NamespacedIngressStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchNetworkingV1NamespacedIngressStatusErrorResponse : IErrorResponse<PatchNetworkingV1NamespacedIngressStatusError>
{
    public static PatchNetworkingV1NamespacedIngressStatusErrorResponse Instance { get; } = new();

    private PatchNetworkingV1NamespacedIngressStatusErrorResponse()
    {
    }

    public Task<PatchNetworkingV1NamespacedIngressStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchNetworkingV1NamespacedIngressStatusError.Create(response, ct);
}
