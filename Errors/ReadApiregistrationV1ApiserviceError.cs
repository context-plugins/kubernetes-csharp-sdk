using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadApiregistrationV1ApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadApiregistrationV1ApiserviceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadApiregistrationV1ApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadApiregistrationV1ApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadApiregistrationV1ApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadApiregistrationV1ApiserviceErrorResponse : IErrorResponse<ReadApiregistrationV1ApiserviceError>
{
    public static ReadApiregistrationV1ApiserviceErrorResponse Instance { get; } = new();

    private ReadApiregistrationV1ApiserviceErrorResponse()
    {
    }

    public Task<ReadApiregistrationV1ApiserviceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadApiregistrationV1ApiserviceError.Create(response, ct);
}
