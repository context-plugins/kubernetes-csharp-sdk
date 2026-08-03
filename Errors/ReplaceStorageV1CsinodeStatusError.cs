using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceStorageV1CsinodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceStorageV1CsinodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceStorageV1CsinodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceStorageV1CsinodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceStorageV1CsinodeStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceStorageV1CsinodeStatusErrorResponse : IErrorResponse<ReplaceStorageV1CsinodeStatusError>
{
    public static ReplaceStorageV1CsinodeStatusErrorResponse Instance { get; } = new();

    private ReplaceStorageV1CsinodeStatusErrorResponse()
    {
    }

    public Task<ReplaceStorageV1CsinodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceStorageV1CsinodeStatusError.Create(response, ct);
}
