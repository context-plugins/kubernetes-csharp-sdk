using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedStatefulSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedStatefulSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedStatefulSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedStatefulSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedStatefulSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedStatefulSetStatusErrorResponse : IErrorResponse<PatchAppsV1NamespacedStatefulSetStatusError>
{
    public static PatchAppsV1NamespacedStatefulSetStatusErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedStatefulSetStatusErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedStatefulSetStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedStatefulSetStatusError.Create(response, ct);
}
