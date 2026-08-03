using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1CsinodeErrorResponse : IErrorResponse<ReadStorageV1CsinodeError>
{
    public static ReadStorageV1CsinodeErrorResponse Instance { get; } = new();

    private ReadStorageV1CsinodeErrorResponse()
    {
    }

    public Task<ReadStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadStorageV1CsinodeError.Create(response, ct);
}
