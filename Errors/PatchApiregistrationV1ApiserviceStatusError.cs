using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchApiregistrationV1ApiserviceStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchApiregistrationV1ApiserviceStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchApiregistrationV1ApiserviceStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchApiregistrationV1ApiserviceStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchApiregistrationV1ApiserviceStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchApiregistrationV1ApiserviceStatusErrorResponse : IErrorResponse<PatchApiregistrationV1ApiserviceStatusError>
{
    public static PatchApiregistrationV1ApiserviceStatusErrorResponse Instance { get; } = new();

    private PatchApiregistrationV1ApiserviceStatusErrorResponse()
    {
    }

    public Task<PatchApiregistrationV1ApiserviceStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchApiregistrationV1ApiserviceStatusError.Create(response, ct);
}
