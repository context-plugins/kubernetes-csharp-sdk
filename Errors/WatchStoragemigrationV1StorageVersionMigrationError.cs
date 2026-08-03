using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStoragemigrationV1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStoragemigrationV1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStoragemigrationV1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStoragemigrationV1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStoragemigrationV1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStoragemigrationV1StorageVersionMigrationErrorResponse : IErrorResponse<WatchStoragemigrationV1StorageVersionMigrationError>
{
    public static WatchStoragemigrationV1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private WatchStoragemigrationV1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<WatchStoragemigrationV1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchStoragemigrationV1StorageVersionMigrationError.Create(response, ct);
}
