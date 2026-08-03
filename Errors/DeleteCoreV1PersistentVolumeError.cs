using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1PersistentVolumeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1PersistentVolumeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1PersistentVolumeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1PersistentVolumeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1PersistentVolumeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1PersistentVolumeErrorResponse : IErrorResponse<DeleteCoreV1PersistentVolumeError>
{
    public static DeleteCoreV1PersistentVolumeErrorResponse Instance { get; } = new();

    private DeleteCoreV1PersistentVolumeErrorResponse()
    {
    }

    public Task<DeleteCoreV1PersistentVolumeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1PersistentVolumeError.Create(response, ct);
}
