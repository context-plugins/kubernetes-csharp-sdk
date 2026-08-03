using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Beta1NamespacedPodGroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Beta1NamespacedPodGroupError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Beta1NamespacedPodGroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Beta1NamespacedPodGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Beta1NamespacedPodGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Beta1NamespacedPodGroupErrorResponse : IErrorResponse<WatchSchedulingV1Beta1NamespacedPodGroupError>
{
    public static WatchSchedulingV1Beta1NamespacedPodGroupErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Beta1NamespacedPodGroupErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Beta1NamespacedPodGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchSchedulingV1Beta1NamespacedPodGroupError.Create(response, ct);
}
