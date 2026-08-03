using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse : IErrorResponse<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError>
{
    public static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse Instance { get; } = new();

    private ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse()
    {
    }

    public Task<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationStatusError.Create(response, ct);
}
