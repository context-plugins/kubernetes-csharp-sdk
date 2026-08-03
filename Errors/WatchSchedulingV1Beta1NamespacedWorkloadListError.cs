using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Beta1NamespacedWorkloadListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Beta1NamespacedWorkloadListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Beta1NamespacedWorkloadListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Beta1NamespacedWorkloadListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Beta1NamespacedWorkloadListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Beta1NamespacedWorkloadListErrorResponse : IErrorResponse<WatchSchedulingV1Beta1NamespacedWorkloadListError>
{
    public static WatchSchedulingV1Beta1NamespacedWorkloadListErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Beta1NamespacedWorkloadListErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Beta1NamespacedWorkloadListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchSchedulingV1Beta1NamespacedWorkloadListError.Create(response, ct);
}
