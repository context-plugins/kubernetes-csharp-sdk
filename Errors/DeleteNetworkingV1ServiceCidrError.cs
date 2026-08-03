using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNetworkingV1ServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNetworkingV1ServiceCidrError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNetworkingV1ServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNetworkingV1ServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNetworkingV1ServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNetworkingV1ServiceCidrErrorResponse : IErrorResponse<DeleteNetworkingV1ServiceCidrError>
{
    public static DeleteNetworkingV1ServiceCidrErrorResponse Instance { get; } = new();

    private DeleteNetworkingV1ServiceCidrErrorResponse()
    {
    }

    public Task<DeleteNetworkingV1ServiceCidrError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNetworkingV1ServiceCidrError.Create(response, ct);
}
