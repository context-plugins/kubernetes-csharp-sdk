using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1StorageClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1StorageClassErrorResponse : IErrorResponse<ReplaceStorageV1StorageClassError>
{
    public static ReplaceStorageV1StorageClassErrorResponse Instance { get; } = new();

    private ReplaceStorageV1StorageClassErrorResponse()
    {
    }

    public Task<ReplaceStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceStorageV1StorageClassError.Create(response, ct);
}
