using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedResourceQuotaListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedResourceQuotaListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedResourceQuotaListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedResourceQuotaListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedResourceQuotaListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedResourceQuotaListErrorResponse : IErrorResponse<WatchCoreV1NamespacedResourceQuotaListError>
{
    public static WatchCoreV1NamespacedResourceQuotaListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedResourceQuotaListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedResourceQuotaListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedResourceQuotaListError.Create(response, ct);
}
