using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionPersistentVolumeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionPersistentVolumeError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionPersistentVolumeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionPersistentVolumeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionPersistentVolumeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionPersistentVolumeErrorResponse : IErrorResponse<DeleteCoreV1CollectionPersistentVolumeError>
{
    public static DeleteCoreV1CollectionPersistentVolumeErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionPersistentVolumeErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionPersistentVolumeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1CollectionPersistentVolumeError.Create(response, ct);
}
