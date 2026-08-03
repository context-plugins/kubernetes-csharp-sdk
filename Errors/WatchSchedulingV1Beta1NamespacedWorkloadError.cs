using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Beta1NamespacedWorkloadError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Beta1NamespacedWorkloadError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Beta1NamespacedWorkloadError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Beta1NamespacedWorkloadError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Beta1NamespacedWorkloadError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Beta1NamespacedWorkloadErrorResponse : IErrorResponse<WatchSchedulingV1Beta1NamespacedWorkloadError>
{
    public static WatchSchedulingV1Beta1NamespacedWorkloadErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Beta1NamespacedWorkloadErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Beta1NamespacedWorkloadError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchSchedulingV1Beta1NamespacedWorkloadError.Create(response, ct);
}
