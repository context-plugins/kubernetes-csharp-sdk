using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1Beta1DeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1Beta1DeviceClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1Beta1DeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1Beta1DeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1Beta1DeviceClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1Beta1DeviceClassErrorResponse : IErrorResponse<ListResourceV1Beta1DeviceClassError>
{
    public static ListResourceV1Beta1DeviceClassErrorResponse Instance { get; } = new();

    private ListResourceV1Beta1DeviceClassErrorResponse()
    {
    }

    public Task<ListResourceV1Beta1DeviceClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListResourceV1Beta1DeviceClassError.Create(response, ct);
}
