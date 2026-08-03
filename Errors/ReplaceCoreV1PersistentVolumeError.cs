using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1PersistentVolumeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1PersistentVolumeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1PersistentVolumeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1PersistentVolumeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1PersistentVolumeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1PersistentVolumeErrorResponse : IErrorResponse<ReplaceCoreV1PersistentVolumeError>
{
    public static ReplaceCoreV1PersistentVolumeErrorResponse Instance { get; } = new();

    private ReplaceCoreV1PersistentVolumeErrorResponse()
    {
    }

    public Task<ReplaceCoreV1PersistentVolumeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1PersistentVolumeError.Create(response, ct);
}
