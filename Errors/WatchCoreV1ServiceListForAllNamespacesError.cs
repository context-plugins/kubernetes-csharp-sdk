using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1ServiceListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1ServiceListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1ServiceListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1ServiceListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1ServiceListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1ServiceListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1ServiceListForAllNamespacesError>
{
    public static WatchCoreV1ServiceListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1ServiceListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1ServiceListForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1ServiceListForAllNamespacesError.Create(response, ct);
}
