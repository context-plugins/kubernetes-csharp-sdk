using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteStorageV1CsinodeErrorResponse : IErrorResponse<DeleteStorageV1CsinodeError>
{
    public static DeleteStorageV1CsinodeErrorResponse Instance { get; } = new();

    private DeleteStorageV1CsinodeErrorResponse()
    {
    }

    public Task<DeleteStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteStorageV1CsinodeError.Create(response, ct);
}
