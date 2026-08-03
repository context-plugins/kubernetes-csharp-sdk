using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchFlowcontrolApiserverV1PriorityLevelConfigurationListErrorResponse : IErrorResponse<WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError>
{
    public static WatchFlowcontrolApiserverV1PriorityLevelConfigurationListErrorResponse Instance { get; } = new();

    private WatchFlowcontrolApiserverV1PriorityLevelConfigurationListErrorResponse()
    {
    }

    public Task<WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchFlowcontrolApiserverV1PriorityLevelConfigurationListError.Create(response, ct);
}
