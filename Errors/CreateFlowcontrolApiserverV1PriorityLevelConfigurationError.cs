using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateFlowcontrolApiserverV1PriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateFlowcontrolApiserverV1PriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateFlowcontrolApiserverV1PriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateFlowcontrolApiserverV1PriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateFlowcontrolApiserverV1PriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse : IErrorResponse<CreateFlowcontrolApiserverV1PriorityLevelConfigurationError>
{
    public static CreateFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private CreateFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<CreateFlowcontrolApiserverV1PriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CreateFlowcontrolApiserverV1PriorityLevelConfigurationError.Create(response, ct);
}
