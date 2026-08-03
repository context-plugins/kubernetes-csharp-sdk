using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedStatefulSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedStatefulSetScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedStatefulSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedStatefulSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedStatefulSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedStatefulSetScaleErrorResponse : IErrorResponse<PatchAppsV1NamespacedStatefulSetScaleError>
{
    public static PatchAppsV1NamespacedStatefulSetScaleErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedStatefulSetScaleErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedStatefulSetScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedStatefulSetScaleError.Create(response, ct);
}
