using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1PersistentVolumeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1PersistentVolumeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1PersistentVolumeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1PersistentVolumeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1PersistentVolumeStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1PersistentVolumeStatusErrorResponse : IErrorResponse<ReplaceCoreV1PersistentVolumeStatusError>
{
    public static ReplaceCoreV1PersistentVolumeStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1PersistentVolumeStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1PersistentVolumeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1PersistentVolumeStatusError.Create(response, ct);
}
