using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedConfigMapListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedConfigMapListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedConfigMapListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedConfigMapListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedConfigMapListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedConfigMapListErrorResponse : IErrorResponse<WatchCoreV1NamespacedConfigMapListError>
{
    public static WatchCoreV1NamespacedConfigMapListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedConfigMapListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedConfigMapListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedConfigMapListError.Create(response, ct);
}
