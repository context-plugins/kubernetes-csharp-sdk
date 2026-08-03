using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStoragemigrationV1StorageVersionMigrationListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStoragemigrationV1StorageVersionMigrationListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStoragemigrationV1StorageVersionMigrationListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStoragemigrationV1StorageVersionMigrationListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStoragemigrationV1StorageVersionMigrationListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStoragemigrationV1StorageVersionMigrationListErrorResponse : IErrorResponse<WatchStoragemigrationV1StorageVersionMigrationListError>
{
    public static WatchStoragemigrationV1StorageVersionMigrationListErrorResponse Instance { get; } = new();

    private WatchStoragemigrationV1StorageVersionMigrationListErrorResponse()
    {
    }

    public Task<WatchStoragemigrationV1StorageVersionMigrationListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchStoragemigrationV1StorageVersionMigrationListError.Create(response, ct);
}
