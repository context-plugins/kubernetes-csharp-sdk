using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedDaemonSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedDaemonSetErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedDaemonSetError>
{
    public static ReplaceAppsV1NamespacedDaemonSetErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedDaemonSetErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedDaemonSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceAppsV1NamespacedDaemonSetError.Create(response, ct);
}
