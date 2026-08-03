using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1IngressClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1IngressClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1IngressClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1IngressClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1IngressClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1IngressClassErrorResponse : IErrorResponse<DeleteNetworkingV1IngressClassError>
{
    public static DeleteNetworkingV1IngressClassErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1IngressClassErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1IngressClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNetworkingV1IngressClassError.Create(response, ct);
}
