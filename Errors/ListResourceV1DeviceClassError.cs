using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListResourceV1DeviceClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListResourceV1DeviceClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListResourceV1DeviceClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListResourceV1DeviceClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListResourceV1DeviceClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListResourceV1DeviceClassErrorResponse : IErrorResponse<ListResourceV1DeviceClassError>
{
    public static ListResourceV1DeviceClassErrorResponse Instance { get; } = new();

    private ListResourceV1DeviceClassErrorResponse()
    {
    }

    public Task<ListResourceV1DeviceClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListResourceV1DeviceClassError.Create(response, ct);
}
