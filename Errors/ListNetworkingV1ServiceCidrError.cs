using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListNetworkingV1ServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListNetworkingV1ServiceCidrError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListNetworkingV1ServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListNetworkingV1ServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListNetworkingV1ServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListNetworkingV1ServiceCidrErrorResponse : IErrorResponse<ListNetworkingV1ServiceCidrError>
{
    public static ListNetworkingV1ServiceCidrErrorResponse Instance { get; } = new();

    private ListNetworkingV1ServiceCidrErrorResponse()
    {
    }

    public Task<ListNetworkingV1ServiceCidrError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListNetworkingV1ServiceCidrError.Create(response, ct);
}
