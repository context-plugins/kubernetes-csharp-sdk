using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedDaemonSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedDaemonSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedDaemonSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedDaemonSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedDaemonSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedDaemonSetStatusErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedDaemonSetStatusError>
{
    public static ReplaceAppsV1NamespacedDaemonSetStatusErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedDaemonSetStatusErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedDaemonSetStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceAppsV1NamespacedDaemonSetStatusError.Create(response, ct);
}
