using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchApiregistrationV1ApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchApiregistrationV1ApiserviceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchApiregistrationV1ApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchApiregistrationV1ApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchApiregistrationV1ApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchApiregistrationV1ApiserviceErrorResponse : IErrorResponse<WatchApiregistrationV1ApiserviceError>
{
    public static WatchApiregistrationV1ApiserviceErrorResponse Instance { get; } = new();

    private WatchApiregistrationV1ApiserviceErrorResponse()
    {
    }

    public Task<WatchApiregistrationV1ApiserviceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchApiregistrationV1ApiserviceError.Create(response, ct);
}
