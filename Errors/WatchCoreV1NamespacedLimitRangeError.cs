using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedLimitRangeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedLimitRangeErrorResponse : IErrorResponse<WatchCoreV1NamespacedLimitRangeError>
{
    public static WatchCoreV1NamespacedLimitRangeErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedLimitRangeErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedLimitRangeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedLimitRangeError.Create(response, ct);
}
