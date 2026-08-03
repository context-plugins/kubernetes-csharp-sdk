using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStoragemigrationV1StorageVersionMigrationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStoragemigrationV1StorageVersionMigrationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStoragemigrationV1StorageVersionMigrationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStoragemigrationV1StorageVersionMigrationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStoragemigrationV1StorageVersionMigrationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStoragemigrationV1StorageVersionMigrationStatusErrorResponse : IErrorResponse<ReadStoragemigrationV1StorageVersionMigrationStatusError>
{
    public static ReadStoragemigrationV1StorageVersionMigrationStatusErrorResponse Instance { get; } = new();

    private ReadStoragemigrationV1StorageVersionMigrationStatusErrorResponse()
    {
    }

    public Task<ReadStoragemigrationV1StorageVersionMigrationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadStoragemigrationV1StorageVersionMigrationStatusError.Create(response, ct);
}
