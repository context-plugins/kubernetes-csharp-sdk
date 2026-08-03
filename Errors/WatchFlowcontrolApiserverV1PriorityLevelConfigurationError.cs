using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchFlowcontrolApiserverV1PriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchFlowcontrolApiserverV1PriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchFlowcontrolApiserverV1PriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchFlowcontrolApiserverV1PriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchFlowcontrolApiserverV1PriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse : IErrorResponse<WatchFlowcontrolApiserverV1PriorityLevelConfigurationError>
{
    public static WatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private WatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<WatchFlowcontrolApiserverV1PriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchFlowcontrolApiserverV1PriorityLevelConfigurationError.Create(response, ct);
}
