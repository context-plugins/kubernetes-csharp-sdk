using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1StorageClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1StorageClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1StorageClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1StorageClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1StorageClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1StorageClassErrorResponse : IErrorResponse<DeleteStorageV1StorageClassError>
{
    public static DeleteStorageV1StorageClassErrorResponse Instance { get; } = new();

    private DeleteStorageV1StorageClassErrorResponse()
    {
    }

    public Task<DeleteStorageV1StorageClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1StorageClassError.Create(response, ct);
}
