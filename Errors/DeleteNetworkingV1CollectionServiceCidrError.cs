using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1CollectionServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1CollectionServiceCidrError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1CollectionServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1CollectionServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1CollectionServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1CollectionServiceCidrErrorResponse : IErrorResponse<DeleteNetworkingV1CollectionServiceCidrError>
{
    public static DeleteNetworkingV1CollectionServiceCidrErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1CollectionServiceCidrErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1CollectionServiceCidrError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteNetworkingV1CollectionServiceCidrError.Create(response, ct);
}
