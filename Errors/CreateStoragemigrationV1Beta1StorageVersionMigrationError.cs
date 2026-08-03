using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStoragemigrationV1Beta1StorageVersionMigrationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStoragemigrationV1Beta1StorageVersionMigrationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStoragemigrationV1Beta1StorageVersionMigrationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStoragemigrationV1Beta1StorageVersionMigrationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStoragemigrationV1Beta1StorageVersionMigrationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStoragemigrationV1Beta1StorageVersionMigrationErrorResponse : IErrorResponse<CreateStoragemigrationV1Beta1StorageVersionMigrationError>
{
    public static CreateStoragemigrationV1Beta1StorageVersionMigrationErrorResponse Instance { get; } = new();

    private CreateStoragemigrationV1Beta1StorageVersionMigrationErrorResponse()
    {
    }

    public Task<CreateStoragemigrationV1Beta1StorageVersionMigrationError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateStoragemigrationV1Beta1StorageVersionMigrationError.Create(response, ct);
}
