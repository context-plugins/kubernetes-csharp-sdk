using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchApiregistrationV1ApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchApiregistrationV1ApiserviceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchApiregistrationV1ApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchApiregistrationV1ApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchApiregistrationV1ApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchApiregistrationV1ApiserviceErrorResponse : IErrorResponse<PatchApiregistrationV1ApiserviceError>
{
    public static PatchApiregistrationV1ApiserviceErrorResponse Instance { get; } = new();

    private PatchApiregistrationV1ApiserviceErrorResponse()
    {
    }

    public Task<PatchApiregistrationV1ApiserviceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchApiregistrationV1ApiserviceError.Create(response, ct);
}
