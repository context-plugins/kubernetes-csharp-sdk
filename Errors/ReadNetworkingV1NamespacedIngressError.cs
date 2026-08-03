using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<ReadNetworkingV1NamespacedIngressError>
{
    public static ReadNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private ReadNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<ReadNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadNetworkingV1NamespacedIngressError.Create(response, ct);
}
