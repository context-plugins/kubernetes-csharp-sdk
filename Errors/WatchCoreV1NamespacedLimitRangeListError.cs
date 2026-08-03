using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedLimitRangeListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedLimitRangeListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedLimitRangeListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedLimitRangeListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedLimitRangeListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedLimitRangeListErrorResponse : IErrorResponse<WatchCoreV1NamespacedLimitRangeListError>
{
    public static WatchCoreV1NamespacedLimitRangeListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedLimitRangeListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedLimitRangeListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedLimitRangeListError.Create(response, ct);
}
