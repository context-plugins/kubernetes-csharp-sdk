using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1CollectionIpaddressError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1CollectionIpaddressError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1CollectionIpaddressError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1CollectionIpaddressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1CollectionIpaddressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1CollectionIpaddressErrorResponse : IErrorResponse<DeleteNetworkingV1CollectionIpaddressError>
{
    public static DeleteNetworkingV1CollectionIpaddressErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1CollectionIpaddressErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1CollectionIpaddressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNetworkingV1CollectionIpaddressError.Create(response, ct);
}
