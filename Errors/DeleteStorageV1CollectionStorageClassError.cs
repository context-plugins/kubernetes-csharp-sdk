using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CollectionStorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CollectionStorageClassError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CollectionStorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CollectionStorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CollectionStorageClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CollectionStorageClassErrorResponse : IErrorResponse<DeleteStorageV1CollectionStorageClassError>
{
    public static DeleteStorageV1CollectionStorageClassErrorResponse Instance { get; } = new();

    private DeleteStorageV1CollectionStorageClassErrorResponse()
    {
    }

    public Task<DeleteStorageV1CollectionStorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1CollectionStorageClassError.Create(response, ct);
}
