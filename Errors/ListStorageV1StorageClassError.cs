using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStorageV1StorageClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStorageV1StorageClassErrorResponse : IErrorResponse<ListStorageV1StorageClassError>
{
    public static ListStorageV1StorageClassErrorResponse Instance { get; } = new();

    private ListStorageV1StorageClassErrorResponse()
    {
    }

    public Task<ListStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListStorageV1StorageClassError.Create(response, ct);
}
