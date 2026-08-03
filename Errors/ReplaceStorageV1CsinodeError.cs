using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1CsinodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1CsinodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1CsinodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1CsinodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1CsinodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1CsinodeErrorResponse : IErrorResponse<ReplaceStorageV1CsinodeError>
{
    public static ReplaceStorageV1CsinodeErrorResponse Instance { get; } = new();

    private ReplaceStorageV1CsinodeErrorResponse()
    {
    }

    public Task<ReplaceStorageV1CsinodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceStorageV1CsinodeError.Create(response, ct);
}
