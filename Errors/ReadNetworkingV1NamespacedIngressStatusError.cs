using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadNetworkingV1NamespacedIngressStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadNetworkingV1NamespacedIngressStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadNetworkingV1NamespacedIngressStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadNetworkingV1NamespacedIngressStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadNetworkingV1NamespacedIngressStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadNetworkingV1NamespacedIngressStatusErrorResponse : IErrorResponse<ReadNetworkingV1NamespacedIngressStatusError>
{
    public static ReadNetworkingV1NamespacedIngressStatusErrorResponse Instance { get; } = new();

    private ReadNetworkingV1NamespacedIngressStatusErrorResponse()
    {
    }

    public Task<ReadNetworkingV1NamespacedIngressStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadNetworkingV1NamespacedIngressStatusError.Create(response, ct);
}
