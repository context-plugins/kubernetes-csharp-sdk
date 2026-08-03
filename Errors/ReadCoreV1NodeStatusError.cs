using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NodeStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NodeStatusErrorResponse : IErrorResponse<ReadCoreV1NodeStatusError>
{
    public static ReadCoreV1NodeStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1NodeStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1NodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NodeStatusError.Create(response, ct);
}
