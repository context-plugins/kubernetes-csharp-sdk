using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedPodExecError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedPodExecError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedPodExecError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedPodExecError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedPodExecError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedPodExecErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedPodExecError>
{
    public static ConnectCoreV1PostNamespacedPodExecErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedPodExecErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedPodExecError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PostNamespacedPodExecError.Create(response, ct);
}
