using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse : IErrorResponse<DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError>
{
    public static DeleteFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private DeleteFlowcontrolApiserverV1PriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteFlowcontrolApiserverV1PriorityLevelConfigurationError.Create(response, ct);
}
