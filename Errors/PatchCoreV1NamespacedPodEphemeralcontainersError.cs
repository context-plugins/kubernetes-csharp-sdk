using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedPodEphemeralcontainersError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedPodEphemeralcontainersError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedPodEphemeralcontainersError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedPodEphemeralcontainersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedPodEphemeralcontainersError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedPodEphemeralcontainersErrorResponse : IErrorResponse<PatchCoreV1NamespacedPodEphemeralcontainersError>
{
    public static PatchCoreV1NamespacedPodEphemeralcontainersErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedPodEphemeralcontainersErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedPodEphemeralcontainersError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCoreV1NamespacedPodEphemeralcontainersError.Create(response, ct);
}
