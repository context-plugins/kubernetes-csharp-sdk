using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1StorageClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1StorageClassErrorResponse : IErrorResponse<ReadStorageV1StorageClassError>
{
    public static ReadStorageV1StorageClassErrorResponse Instance { get; } = new();

    private ReadStorageV1StorageClassErrorResponse()
    {
    }

    public Task<ReadStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadStorageV1StorageClassError.Create(response, ct);
}
