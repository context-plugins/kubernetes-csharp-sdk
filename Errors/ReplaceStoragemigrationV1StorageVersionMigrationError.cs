using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStoragemigrationV1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStoragemigrationV1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStoragemigrationV1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStoragemigrationV1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStoragemigrationV1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStoragemigrationV1StorageVersionMigrationErrorResponse : IErrorResponse<ReplaceStoragemigrationV1StorageVersionMigrationError>
{
    public static ReplaceStoragemigrationV1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private ReplaceStoragemigrationV1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<ReplaceStoragemigrationV1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceStoragemigrationV1StorageVersionMigrationError.Create(response, ct);
}
