using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadStorageV1CsinodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadStorageV1CsinodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadStorageV1CsinodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadStorageV1CsinodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadStorageV1CsinodeStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadStorageV1CsinodeStatusErrorResponse : IErrorResponse<ReadStorageV1CsinodeStatusError>
{
    public static ReadStorageV1CsinodeStatusErrorResponse Instance { get; } = new();

    private ReadStorageV1CsinodeStatusErrorResponse()
    {
    }

    public Task<ReadStorageV1CsinodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadStorageV1CsinodeStatusError.Create(response, ct);
}
