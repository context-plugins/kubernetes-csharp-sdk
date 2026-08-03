using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchStoragemigrationV1StorageVersionMigrationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchStoragemigrationV1StorageVersionMigrationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchStoragemigrationV1StorageVersionMigrationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchStoragemigrationV1StorageVersionMigrationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchStoragemigrationV1StorageVersionMigrationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchStoragemigrationV1StorageVersionMigrationStatusErrorResponse : IErrorResponse<PatchStoragemigrationV1StorageVersionMigrationStatusError>
{
    public static PatchStoragemigrationV1StorageVersionMigrationStatusErrorResponse Instance { get; } = new();

    private PatchStoragemigrationV1StorageVersionMigrationStatusErrorResponse()
    {
    }

    public Task<PatchStoragemigrationV1StorageVersionMigrationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchStoragemigrationV1StorageVersionMigrationStatusError.Create(response, ct);
}
