using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStorageV1StorageClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStorageV1StorageClassErrorResponse : IErrorResponse<CreateStorageV1StorageClassError>
{
    public static CreateStorageV1StorageClassErrorResponse Instance { get; } = new();

    private CreateStorageV1StorageClassErrorResponse()
    {
    }

    public Task<CreateStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateStorageV1StorageClassError.Create(response, ct);
}
