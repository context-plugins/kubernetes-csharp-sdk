using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Beta1WorkloadListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Beta1WorkloadListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Beta1WorkloadListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Beta1WorkloadListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Beta1WorkloadListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Beta1WorkloadListForAllNamespacesErrorResponse : IErrorResponse<WatchSchedulingV1Beta1WorkloadListForAllNamespacesError>
{
    public static WatchSchedulingV1Beta1WorkloadListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Beta1WorkloadListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Beta1WorkloadListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchSchedulingV1Beta1WorkloadListForAllNamespacesError.Create(response, ct);
}
