using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationErrorResponse : IErrorResponse<DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError>
{
    public static DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationErrorResponse Instance { get; } = new();

    private DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationErrorResponse()
    {
    }

    public Task<DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteFlowcontrolApiserverV1CollectionPriorityLevelConfigurationError.Create(response, ct);
}
