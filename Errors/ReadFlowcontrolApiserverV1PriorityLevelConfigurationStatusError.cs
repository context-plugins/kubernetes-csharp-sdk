using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse : IErrorResponse<ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError>
{
    public static ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse Instance { get; } = new();

    private ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse()
    {
    }

    public Task<ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadFlowcontrolApiserverV1PriorityLevelConfigurationStatusError.Create(response, ct);
}
