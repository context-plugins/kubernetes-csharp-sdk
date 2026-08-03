using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceNetworkingV1ServiceCidrstatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceNetworkingV1ServiceCidrstatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceNetworkingV1ServiceCidrstatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceNetworkingV1ServiceCidrstatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceNetworkingV1ServiceCidrstatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceNetworkingV1ServiceCidrstatusErrorResponse : IErrorResponse<ReplaceNetworkingV1ServiceCidrstatusError>
{
    public static ReplaceNetworkingV1ServiceCidrstatusErrorResponse Instance { get; } = new();

    private ReplaceNetworkingV1ServiceCidrstatusErrorResponse()
    {
    }

    public Task<ReplaceNetworkingV1ServiceCidrstatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceNetworkingV1ServiceCidrstatusError.Create(response, ct);
}
