using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchSchedulingV1Beta1NamespacedPodGroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchSchedulingV1Beta1NamespacedPodGroupError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchSchedulingV1Beta1NamespacedPodGroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchSchedulingV1Beta1NamespacedPodGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchSchedulingV1Beta1NamespacedPodGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchSchedulingV1Beta1NamespacedPodGroupErrorResponse : IErrorResponse<PatchSchedulingV1Beta1NamespacedPodGroupError>
{
    public static PatchSchedulingV1Beta1NamespacedPodGroupErrorResponse Instance { get; } = new();

    private PatchSchedulingV1Beta1NamespacedPodGroupErrorResponse()
    {
    }

    public Task<PatchSchedulingV1Beta1NamespacedPodGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchSchedulingV1Beta1NamespacedPodGroupError.Create(response, ct);
}
