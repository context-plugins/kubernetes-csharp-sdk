using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NodeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NodeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NodeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NodeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NodeError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NodeErrorResponse : IErrorResponse<ReadCoreV1NodeError>
{
    public static ReadCoreV1NodeErrorResponse Instance { get; } = new();

    private ReadCoreV1NodeErrorResponse()
    {
    }

    public Task<ReadCoreV1NodeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NodeError.Create(response, ct);
}
