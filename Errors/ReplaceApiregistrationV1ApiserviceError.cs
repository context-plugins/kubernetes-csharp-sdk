using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceApiregistrationV1ApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceApiregistrationV1ApiserviceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceApiregistrationV1ApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceApiregistrationV1ApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceApiregistrationV1ApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceApiregistrationV1ApiserviceErrorResponse : IErrorResponse<ReplaceApiregistrationV1ApiserviceError>
{
    public static ReplaceApiregistrationV1ApiserviceErrorResponse Instance { get; } = new();

    private ReplaceApiregistrationV1ApiserviceErrorResponse()
    {
    }

    public Task<ReplaceApiregistrationV1ApiserviceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceApiregistrationV1ApiserviceError.Create(response, ct);
}
