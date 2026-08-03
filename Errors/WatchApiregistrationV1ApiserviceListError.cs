using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchApiregistrationV1ApiserviceListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchApiregistrationV1ApiserviceListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchApiregistrationV1ApiserviceListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchApiregistrationV1ApiserviceListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchApiregistrationV1ApiserviceListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchApiregistrationV1ApiserviceListErrorResponse : IErrorResponse<WatchApiregistrationV1ApiserviceListError>
{
    public static WatchApiregistrationV1ApiserviceListErrorResponse Instance { get; } = new();

    private WatchApiregistrationV1ApiserviceListErrorResponse()
    {
    }

    public Task<WatchApiregistrationV1ApiserviceListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchApiregistrationV1ApiserviceListError.Create(response, ct);
}
