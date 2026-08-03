using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1PersistentVolumeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1PersistentVolumeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1PersistentVolumeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1PersistentVolumeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1PersistentVolumeStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1PersistentVolumeStatusErrorResponse : IErrorResponse<ReadCoreV1PersistentVolumeStatusError>
{
    public static ReadCoreV1PersistentVolumeStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1PersistentVolumeStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1PersistentVolumeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1PersistentVolumeStatusError.Create(response, ct);
}
