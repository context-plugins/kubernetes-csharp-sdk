using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1ReplicationControllerListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1ReplicationControllerListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1ReplicationControllerListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1ReplicationControllerListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1ReplicationControllerListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1ReplicationControllerListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1ReplicationControllerListForAllNamespacesError>
{
    public static WatchCoreV1ReplicationControllerListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1ReplicationControllerListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1ReplicationControllerListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1ReplicationControllerListForAllNamespacesError.Create(response, ct);
}
