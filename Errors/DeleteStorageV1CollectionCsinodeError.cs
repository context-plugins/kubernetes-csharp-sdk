using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CollectionCsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CollectionCsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CollectionCsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CollectionCsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CollectionCsinodeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CollectionCsinodeErrorResponse : IErrorResponse<DeleteStorageV1CollectionCsinodeError>
{
    public static DeleteStorageV1CollectionCsinodeErrorResponse Instance { get; } = new();

    private DeleteStorageV1CollectionCsinodeErrorResponse()
    {
    }

    public Task<DeleteStorageV1CollectionCsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1CollectionCsinodeError.Create(response, ct);
}
