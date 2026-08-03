using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1CsinodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1CsinodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1CsinodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1CsinodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1CsinodeStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1CsinodeStatusErrorResponse : IErrorResponse<PatchStorageV1CsinodeStatusError>
{
    public static PatchStorageV1CsinodeStatusErrorResponse Instance { get; } = new();

    private PatchStorageV1CsinodeStatusErrorResponse()
    {
    }

    public Task<PatchStorageV1CsinodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1CsinodeStatusError.Create(response, ct);
}
