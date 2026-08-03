using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStorageV1StorageClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStorageV1StorageClassErrorResponse : IErrorResponse<PatchStorageV1StorageClassError>
{
    public static PatchStorageV1StorageClassErrorResponse Instance { get; } = new();

    private PatchStorageV1StorageClassErrorResponse()
    {
    }

    public Task<PatchStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchStorageV1StorageClassError.Create(response, ct);
}
