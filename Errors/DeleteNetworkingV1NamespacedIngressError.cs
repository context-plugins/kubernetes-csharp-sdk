using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1NamespacedIngressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1NamespacedIngressError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1NamespacedIngressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1NamespacedIngressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1NamespacedIngressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1NamespacedIngressErrorResponse : IErrorResponse<DeleteNetworkingV1NamespacedIngressError>
{
    public static DeleteNetworkingV1NamespacedIngressErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1NamespacedIngressErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1NamespacedIngressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNetworkingV1NamespacedIngressError.Create(response, ct);
}
