using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1ComponentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1ComponentStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1ComponentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1ComponentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1ComponentStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1ComponentStatusErrorResponse : IErrorResponse<ReadCoreV1ComponentStatusError>
{
    public static ReadCoreV1ComponentStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1ComponentStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1ComponentStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1ComponentStatusError.Create(response, ct);
}
