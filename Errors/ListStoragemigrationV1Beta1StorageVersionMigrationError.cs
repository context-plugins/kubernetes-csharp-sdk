using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListStoragemigrationV1Beta1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListStoragemigrationV1Beta1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListStoragemigrationV1Beta1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListStoragemigrationV1Beta1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListStoragemigrationV1Beta1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListStoragemigrationV1Beta1StorageVersionMigrationErrorResponse : IErrorResponse<ListStoragemigrationV1Beta1StorageVersionMigrationError>
{
    public static ListStoragemigrationV1Beta1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private ListStoragemigrationV1Beta1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<ListStoragemigrationV1Beta1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListStoragemigrationV1Beta1StorageVersionMigrationError.Create(response, ct);
}
