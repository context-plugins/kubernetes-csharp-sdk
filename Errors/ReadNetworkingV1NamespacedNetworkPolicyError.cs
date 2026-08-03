using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadNetworkingV1NamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadNetworkingV1NamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadNetworkingV1NamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadNetworkingV1NamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadNetworkingV1NamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadNetworkingV1NamespacedNetworkPolicyErrorResponse : IErrorResponse<ReadNetworkingV1NamespacedNetworkPolicyError>
{
    public static ReadNetworkingV1NamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private ReadNetworkingV1NamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<ReadNetworkingV1NamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadNetworkingV1NamespacedNetworkPolicyError.Create(response, ct);
}
