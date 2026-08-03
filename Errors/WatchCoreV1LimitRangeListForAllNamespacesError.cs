using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1LimitRangeListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1LimitRangeListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1LimitRangeListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1LimitRangeListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1LimitRangeListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1LimitRangeListForAllNamespacesErrorResponse : IErrorResponse<WatchCoreV1LimitRangeListForAllNamespacesError>
{
    public static WatchCoreV1LimitRangeListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchCoreV1LimitRangeListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchCoreV1LimitRangeListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1LimitRangeListForAllNamespacesError.Create(response, ct);
}
