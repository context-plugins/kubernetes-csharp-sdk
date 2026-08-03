using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1VolumeAttributesClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1VolumeAttributesClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1VolumeAttributesClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1VolumeAttributesClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1VolumeAttributesClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1VolumeAttributesClassErrorResponse : IErrorResponse<DeleteStorageV1VolumeAttributesClassError>
{
    public static DeleteStorageV1VolumeAttributesClassErrorResponse Instance { get; } = new();

    private DeleteStorageV1VolumeAttributesClassErrorResponse()
    {
    }

    public Task<DeleteStorageV1VolumeAttributesClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1VolumeAttributesClassError.Create(response, ct);
}
