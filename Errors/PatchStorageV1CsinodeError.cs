using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1CsinodeErrorResponse : IErrorResponse<PatchStorageV1CsinodeError>
{
    public static PatchStorageV1CsinodeErrorResponse Instance { get; } = new();

    private PatchStorageV1CsinodeErrorResponse()
    {
    }

    public Task<PatchStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1CsinodeError.Create(response, ct);
}
