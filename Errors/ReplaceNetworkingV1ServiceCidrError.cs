using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1ServiceCidrError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1ServiceCidrError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1ServiceCidrError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1ServiceCidrError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1ServiceCidrError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1ServiceCidrErrorResponse : IErrorResponse<ReplaceNetworkingV1ServiceCidrError>
{
    public static ReplaceNetworkingV1ServiceCidrErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1ServiceCidrErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1ServiceCidrError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceNetworkingV1ServiceCidrError.Create(response, ct);
}
