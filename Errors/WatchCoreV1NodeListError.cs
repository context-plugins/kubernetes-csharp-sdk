using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NodeListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NodeListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NodeListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NodeListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NodeListError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NodeListErrorResponse : IErrorResponse<WatchCoreV1NodeListError>
{
    public static WatchCoreV1NodeListErrorResponse Instance { get; } = new();

    private WatchCoreV1NodeListErrorResponse()
    {
    }

    public Task<WatchCoreV1NodeListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NodeListError.Create(response, ct);
}
