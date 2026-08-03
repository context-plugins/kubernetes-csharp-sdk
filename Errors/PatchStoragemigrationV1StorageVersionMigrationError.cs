using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStoragemigrationV1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStoragemigrationV1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStoragemigrationV1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStoragemigrationV1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStoragemigrationV1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStoragemigrationV1StorageVersionMigrationErrorResponse : IErrorResponse<PatchStoragemigrationV1StorageVersionMigrationError>
{
    public static PatchStoragemigrationV1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private PatchStoragemigrationV1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<PatchStoragemigrationV1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchStoragemigrationV1StorageVersionMigrationError.Create(response, ct);
}
