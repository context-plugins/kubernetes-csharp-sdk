using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1NamespacedIngressStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1NamespacedIngressStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1NamespacedIngressStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1NamespacedIngressStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1NamespacedIngressStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1NamespacedIngressStatusErrorResponse : IErrorResponse<ReplaceNetworkingV1NamespacedIngressStatusError>
{
    public static ReplaceNetworkingV1NamespacedIngressStatusErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1NamespacedIngressStatusErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1NamespacedIngressStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceNetworkingV1NamespacedIngressStatusError.Create(response, ct);
}
