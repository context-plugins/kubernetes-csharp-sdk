using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1PriorityClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1PriorityClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1PriorityClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1PriorityClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1PriorityClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1PriorityClassErrorResponse : IErrorResponse<WatchSchedulingV1PriorityClassError>
{
    public static WatchSchedulingV1PriorityClassErrorResponse Instance { get; } = new();

    private WatchSchedulingV1PriorityClassErrorResponse()
    {
    }

    public Task<WatchSchedulingV1PriorityClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchSchedulingV1PriorityClassError.Create(response, ct);
}
