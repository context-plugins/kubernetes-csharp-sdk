using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesErrorResponse : IErrorResponse<WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError>
{
    public static WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchSchedulingV1Alpha3CompositePodGroupListForAllNamespacesError.Create(response, ct);
}
