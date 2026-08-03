using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStoragemigrationV1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStoragemigrationV1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStoragemigrationV1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStoragemigrationV1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStoragemigrationV1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStoragemigrationV1StorageVersionMigrationErrorResponse : IErrorResponse<ReadStoragemigrationV1StorageVersionMigrationError>
{
    public static ReadStoragemigrationV1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private ReadStoragemigrationV1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<ReadStoragemigrationV1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadStoragemigrationV1StorageVersionMigrationError.Create(response, ct);
}
