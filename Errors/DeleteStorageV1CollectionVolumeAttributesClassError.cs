using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CollectionVolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CollectionVolumeAttributesClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CollectionVolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CollectionVolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CollectionVolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CollectionVolumeAttributesClassErrorResponse : IErrorResponse<DeleteStorageV1CollectionVolumeAttributesClassError>
{
    public static DeleteStorageV1CollectionVolumeAttributesClassErrorResponse Instance { get; } = new();

    private DeleteStorageV1CollectionVolumeAttributesClassErrorResponse()
    {
    }

    public Task<DeleteStorageV1CollectionVolumeAttributesClassError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteStorageV1CollectionVolumeAttributesClassError.Create(response, ct);
}
