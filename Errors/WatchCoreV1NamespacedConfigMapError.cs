using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedConfigMapError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedConfigMapError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedConfigMapError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedConfigMapError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedConfigMapError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedConfigMapErrorResponse : IErrorResponse<WatchCoreV1NamespacedConfigMapError>
{
    public static WatchCoreV1NamespacedConfigMapErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedConfigMapErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedConfigMapError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedConfigMapError.Create(response, ct);
}
