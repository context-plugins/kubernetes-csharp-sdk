using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1ResourceQuotaListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1ResourceQuotaListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1ResourceQuotaListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1ResourceQuotaListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1ResourceQuotaListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1ResourceQuotaListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1ResourceQuotaListForAllNamespacesError>
{
    public static WatchCoreV1ResourceQuotaListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1ResourceQuotaListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1ResourceQuotaListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1ResourceQuotaListForAllNamespacesError.Create(response, ct);
}
