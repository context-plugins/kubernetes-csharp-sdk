using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1ConfigMapListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1ConfigMapListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1ConfigMapListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1ConfigMapListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1ConfigMapListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1ConfigMapListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1ConfigMapListForAllNamespacesError>
{
    public static WatchCoreV1ConfigMapListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1ConfigMapListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1ConfigMapListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1ConfigMapListForAllNamespacesError.Create(response, ct);
}
