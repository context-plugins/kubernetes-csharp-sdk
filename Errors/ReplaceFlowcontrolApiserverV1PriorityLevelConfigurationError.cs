using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse : IErrorResponse<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError>
{
    public static ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceFlowcontrolApiserverV1PriorityLevelConfigurationError.Create(response, ct);
}
