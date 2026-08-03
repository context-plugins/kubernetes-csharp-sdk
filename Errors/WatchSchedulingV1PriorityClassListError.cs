using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1PriorityClassListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1PriorityClassListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1PriorityClassListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1PriorityClassListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1PriorityClassListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1PriorityClassListErrorResponse : IErrorResponse<WatchSchedulingV1PriorityClassListError>
{
    public static WatchSchedulingV1PriorityClassListErrorResponse Instance { get; } = new();

    private WatchSchedulingV1PriorityClassListErrorResponse()
    {
    }

    public Task<WatchSchedulingV1PriorityClassListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchSchedulingV1PriorityClassListError.Create(response, ct);
}
