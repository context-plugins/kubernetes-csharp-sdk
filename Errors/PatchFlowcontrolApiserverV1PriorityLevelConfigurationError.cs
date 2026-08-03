using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchFlowcontrolApiserverV1PriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchFlowcontrolApiserverV1PriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchFlowcontrolApiserverV1PriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchFlowcontrolApiserverV1PriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchFlowcontrolApiserverV1PriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse : IErrorResponse<PatchFlowcontrolApiserverV1PriorityLevelConfigurationError>
{
    public static PatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private PatchFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<PatchFlowcontrolApiserverV1PriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchFlowcontrolApiserverV1PriorityLevelConfigurationError.Create(response, ct);
}
