using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse : IErrorResponse<PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError>
{
    public static PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse Instance { get; } = new();

    private PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusErrorResponse()
    {
    }

    public Task<PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchFlowcontrolApiserverV1PriorityLevelConfigurationStatusError.Create(response, ct);
}
