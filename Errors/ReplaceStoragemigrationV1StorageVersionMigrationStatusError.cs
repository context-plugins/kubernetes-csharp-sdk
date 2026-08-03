using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStoragemigrationV1StorageVersionMigrationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStoragemigrationV1StorageVersionMigrationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStoragemigrationV1StorageVersionMigrationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStoragemigrationV1StorageVersionMigrationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStoragemigrationV1StorageVersionMigrationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStoragemigrationV1StorageVersionMigrationStatusErrorResponse : IErrorResponse<ReplaceStoragemigrationV1StorageVersionMigrationStatusError>
{
    public static ReplaceStoragemigrationV1StorageVersionMigrationStatusErrorResponse Instance { get; } = new();

    private ReplaceStoragemigrationV1StorageVersionMigrationStatusErrorResponse()
    {
    }

    public Task<ReplaceStoragemigrationV1StorageVersionMigrationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceStoragemigrationV1StorageVersionMigrationStatusError.Create(response, ct);
}
