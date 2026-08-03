using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta2DeviceClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta2DeviceClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta2DeviceClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta2DeviceClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta2DeviceClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta2DeviceClassListErrorResponse : IErrorResponse<WatchResourceV1Beta2DeviceClassListError>
{
    public static WatchResourceV1Beta2DeviceClassListErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta2DeviceClassListErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta2DeviceClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchResourceV1Beta2DeviceClassListError.Create(response, ct);
}
