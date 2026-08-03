using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1Beta1DeviceClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1Beta1DeviceClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1Beta1DeviceClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1Beta1DeviceClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1Beta1DeviceClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1Beta1DeviceClassListErrorResponse : IErrorResponse<WatchResourceV1Beta1DeviceClassListError>
{
    public static WatchResourceV1Beta1DeviceClassListErrorResponse Instance { get; } = new();

    private WatchResourceV1Beta1DeviceClassListErrorResponse()
    {
    }

    public Task<WatchResourceV1Beta1DeviceClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchResourceV1Beta1DeviceClassListError.Create(response, ct);
}
