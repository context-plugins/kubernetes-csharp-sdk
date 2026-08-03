using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchNetworkingV1ServiceCidrstatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchNetworkingV1ServiceCidrstatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchNetworkingV1ServiceCidrstatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchNetworkingV1ServiceCidrstatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchNetworkingV1ServiceCidrstatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchNetworkingV1ServiceCidrstatusErrorResponse : IErrorResponse<PatchNetworkingV1ServiceCidrstatusError>
{
    public static PatchNetworkingV1ServiceCidrstatusErrorResponse Instance { get; } = new();

    private PatchNetworkingV1ServiceCidrstatusErrorResponse()
    {
    }

    public Task<PatchNetworkingV1ServiceCidrstatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchNetworkingV1ServiceCidrstatusError.Create(response, ct);
}
