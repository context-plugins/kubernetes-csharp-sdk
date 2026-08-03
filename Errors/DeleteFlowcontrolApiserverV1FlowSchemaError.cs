using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteFlowcontrolApiserverV1FlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteFlowcontrolApiserverV1FlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteFlowcontrolApiserverV1FlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteFlowcontrolApiserverV1FlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteFlowcontrolApiserverV1FlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteFlowcontrolApiserverV1FlowSchemaErrorResponse : IErrorResponse<DeleteFlowcontrolApiserverV1FlowSchemaError>
{
    public static DeleteFlowcontrolApiserverV1FlowSchemaErrorResponse Instance { get; } = new();

    private DeleteFlowcontrolApiserverV1FlowSchemaErrorResponse()
    {
    }

    public Task<DeleteFlowcontrolApiserverV1FlowSchemaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteFlowcontrolApiserverV1FlowSchemaError.Create(response, ct);
}
