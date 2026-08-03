using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1CollectionIngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1CollectionIngressClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1CollectionIngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1CollectionIngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1CollectionIngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1CollectionIngressClassErrorResponse : IErrorResponse<DeleteNetworkingV1CollectionIngressClassError>
{
    public static DeleteNetworkingV1CollectionIngressClassErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1CollectionIngressClassErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1CollectionIngressClassError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteNetworkingV1CollectionIngressClassError.Create(response, ct);
}
