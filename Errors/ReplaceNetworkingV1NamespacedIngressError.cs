using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<ReplaceNetworkingV1NamespacedIngressError>
{
    public static ReplaceNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceNetworkingV1NamespacedIngressError.Create(response, ct);
}
