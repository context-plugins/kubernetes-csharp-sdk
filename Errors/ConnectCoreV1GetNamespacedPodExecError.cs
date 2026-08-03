using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNamespacedPodExecError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNamespacedPodExecError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNamespacedPodExecError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNamespacedPodExecError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNamespacedPodExecError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNamespacedPodExecErrorResponse : IErrorResponse<ConnectCoreV1GetNamespacedPodExecError>
{
    public static ConnectCoreV1GetNamespacedPodExecErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNamespacedPodExecErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNamespacedPodExecError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNamespacedPodExecError.Create(response, ct);
}
