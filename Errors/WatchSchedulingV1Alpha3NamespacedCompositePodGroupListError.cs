using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchSchedulingV1Alpha3NamespacedCompositePodGroupListErrorResponse : IErrorResponse<WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError>
{
    public static WatchSchedulingV1Alpha3NamespacedCompositePodGroupListErrorResponse Instance { get; } = new();

    private WatchSchedulingV1Alpha3NamespacedCompositePodGroupListErrorResponse()
    {
    }

    public Task<WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchSchedulingV1Alpha3NamespacedCompositePodGroupListError.Create(response, ct);
}
