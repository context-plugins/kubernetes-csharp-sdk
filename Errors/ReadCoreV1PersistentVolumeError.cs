using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1PersistentVolumeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1PersistentVolumeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1PersistentVolumeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1PersistentVolumeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1PersistentVolumeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1PersistentVolumeErrorResponse : IErrorResponse<ReadCoreV1PersistentVolumeError>
{
    public static ReadCoreV1PersistentVolumeErrorResponse Instance { get; } = new();

    private ReadCoreV1PersistentVolumeErrorResponse()
    {
    }

    public Task<ReadCoreV1PersistentVolumeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1PersistentVolumeError.Create(response, ct);
}
