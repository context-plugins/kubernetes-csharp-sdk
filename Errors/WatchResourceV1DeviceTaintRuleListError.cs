using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchResourceV1DeviceTaintRuleListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchResourceV1DeviceTaintRuleListError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchResourceV1DeviceTaintRuleListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchResourceV1DeviceTaintRuleListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchResourceV1DeviceTaintRuleListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchResourceV1DeviceTaintRuleListErrorResponse : IErrorResponse<WatchResourceV1DeviceTaintRuleListError>
{
    public static WatchResourceV1DeviceTaintRuleListErrorResponse Instance { get; } = new();

    private WatchResourceV1DeviceTaintRuleListErrorResponse()
    {
    }

    public Task<WatchResourceV1DeviceTaintRuleListError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchResourceV1DeviceTaintRuleListError.Create(response, ct);
}
