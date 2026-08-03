using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateStorageV1CsinodeErrorResponse : IErrorResponse<CreateStorageV1CsinodeError>
{
    public static CreateStorageV1CsinodeErrorResponse Instance { get; } = new();

    private CreateStorageV1CsinodeErrorResponse()
    {
    }

    public Task<CreateStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateStorageV1CsinodeError.Create(response, ct);
}
