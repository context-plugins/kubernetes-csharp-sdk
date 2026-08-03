using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStoragemigrationV1CollectionStorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStoragemigrationV1CollectionStorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStoragemigrationV1CollectionStorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStoragemigrationV1CollectionStorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStoragemigrationV1CollectionStorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStoragemigrationV1CollectionStorageVersionMigrationErrorResponse : IErrorResponse<DeleteStoragemigrationV1CollectionStorageVersionMigrationError>
{
    public static DeleteStoragemigrationV1CollectionStorageVersionMigrationErrorResponse Instance { get; } = new();

    private DeleteStoragemigrationV1CollectionStorageVersionMigrationErrorResponse()
    {
    }

    public Task<DeleteStoragemigrationV1CollectionStorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteStoragemigrationV1CollectionStorageVersionMigrationError.Create(response, ct);
}
