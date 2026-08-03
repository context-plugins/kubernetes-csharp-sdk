using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchStoragemigrationV1Beta1StorageVersionMigrationListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchStoragemigrationV1Beta1StorageVersionMigrationListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchStoragemigrationV1Beta1StorageVersionMigrationListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchStoragemigrationV1Beta1StorageVersionMigrationListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchStoragemigrationV1Beta1StorageVersionMigrationListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchStoragemigrationV1Beta1StorageVersionMigrationListErrorResponse : IErrorResponse<WatchStoragemigrationV1Beta1StorageVersionMigrationListError>
{
    public static WatchStoragemigrationV1Beta1StorageVersionMigrationListErrorResponse Instance { get; } = new();

    private WatchStoragemigrationV1Beta1StorageVersionMigrationListErrorResponse()
    {
    }

    public Task<WatchStoragemigrationV1Beta1StorageVersionMigrationListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchStoragemigrationV1Beta1StorageVersionMigrationListError.Create(response, ct);
}
