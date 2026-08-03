using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CollectionCsidriverError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CollectionCsidriverError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CollectionCsidriverError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CollectionCsidriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CollectionCsidriverError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CollectionCsidriverErrorResponse : IErrorResponse<DeleteStorageV1CollectionCsidriverError>
{
    public static DeleteStorageV1CollectionCsidriverErrorResponse Instance { get; } = new();

    private DeleteStorageV1CollectionCsidriverErrorResponse()
    {
    }

    public Task<DeleteStorageV1CollectionCsidriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1CollectionCsidriverError.Create(response, ct);
}
