using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1CollectionNamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1CollectionNamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1CollectionNamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1CollectionNamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1CollectionNamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1CollectionNamespacedNetworkPolicyErrorResponse : IErrorResponse<DeleteNetworkingV1CollectionNamespacedNetworkPolicyError>
{
    public static DeleteNetworkingV1CollectionNamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1CollectionNamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1CollectionNamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteNetworkingV1CollectionNamespacedNetworkPolicyError.Create(response, ct);
}
