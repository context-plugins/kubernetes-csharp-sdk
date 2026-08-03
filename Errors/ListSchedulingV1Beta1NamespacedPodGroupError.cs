using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListSchedulingV1Beta1NamespacedPodGroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListSchedulingV1Beta1NamespacedPodGroupError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListSchedulingV1Beta1NamespacedPodGroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListSchedulingV1Beta1NamespacedPodGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListSchedulingV1Beta1NamespacedPodGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListSchedulingV1Beta1NamespacedPodGroupErrorResponse : IErrorResponse<ListSchedulingV1Beta1NamespacedPodGroupError>
{
    public static ListSchedulingV1Beta1NamespacedPodGroupErrorResponse Instance { get; } = new();

    private ListSchedulingV1Beta1NamespacedPodGroupErrorResponse()
    {
    }

    public Task<ListSchedulingV1Beta1NamespacedPodGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListSchedulingV1Beta1NamespacedPodGroupError.Create(response, ct);
}
