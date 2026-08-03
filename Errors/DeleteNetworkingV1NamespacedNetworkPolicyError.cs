using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1NamespacedNetworkPolicyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1NamespacedNetworkPolicyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1NamespacedNetworkPolicyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1NamespacedNetworkPolicyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1NamespacedNetworkPolicyError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1NamespacedNetworkPolicyErrorResponse : IErrorResponse<DeleteNetworkingV1NamespacedNetworkPolicyError>
{
    public static DeleteNetworkingV1NamespacedNetworkPolicyErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1NamespacedNetworkPolicyErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1NamespacedNetworkPolicyError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteNetworkingV1NamespacedNetworkPolicyError.Create(response, ct);
}
