using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedDaemonSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedDaemonSetErrorResponse : IErrorResponse<PatchAppsV1NamespacedDaemonSetError>
{
    public static PatchAppsV1NamespacedDaemonSetErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedDaemonSetErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedDaemonSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedDaemonSetError.Create(response, ct);
}
