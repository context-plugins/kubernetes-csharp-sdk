using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedDaemonSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedDaemonSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedDaemonSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedDaemonSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedDaemonSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedDaemonSetStatusErrorResponse : IErrorResponse<PatchAppsV1NamespacedDaemonSetStatusError>
{
    public static PatchAppsV1NamespacedDaemonSetStatusErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedDaemonSetStatusErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedDaemonSetStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedDaemonSetStatusError.Create(response, ct);
}
