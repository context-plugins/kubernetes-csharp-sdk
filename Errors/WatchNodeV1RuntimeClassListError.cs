using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchNodeV1RuntimeClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchNodeV1RuntimeClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchNodeV1RuntimeClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchNodeV1RuntimeClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchNodeV1RuntimeClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchNodeV1RuntimeClassListErrorResponse : IErrorResponse<WatchNodeV1RuntimeClassListError>
{
    public static WatchNodeV1RuntimeClassListErrorResponse Instance { get; } = new();

    private WatchNodeV1RuntimeClassListErrorResponse()
    {
    }

    public Task<WatchNodeV1RuntimeClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchNodeV1RuntimeClassListError.Create(response, ct);
}
