using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PostNamespacedPodPortforwardError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PostNamespacedPodPortforwardError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PostNamespacedPodPortforwardError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PostNamespacedPodPortforwardError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PostNamespacedPodPortforwardError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PostNamespacedPodPortforwardErrorResponse : IErrorResponse<ConnectCoreV1PostNamespacedPodPortforwardError>
{
    public static ConnectCoreV1PostNamespacedPodPortforwardErrorResponse Instance { get; } = new();

    private ConnectCoreV1PostNamespacedPodPortforwardErrorResponse()
    {
    }

    public Task<ConnectCoreV1PostNamespacedPodPortforwardError> Map(HttpResponseMessage response,
        CancellationToken ct) => ConnectCoreV1PostNamespacedPodPortforwardError.Create(response, ct);
}
