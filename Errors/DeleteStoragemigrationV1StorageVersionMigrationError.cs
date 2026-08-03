using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStoragemigrationV1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStoragemigrationV1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStoragemigrationV1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStoragemigrationV1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStoragemigrationV1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStoragemigrationV1StorageVersionMigrationErrorResponse : IErrorResponse<DeleteStoragemigrationV1StorageVersionMigrationError>
{
    public static DeleteStoragemigrationV1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private DeleteStoragemigrationV1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<DeleteStoragemigrationV1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteStoragemigrationV1StorageVersionMigrationError.Create(response, ct);
}
