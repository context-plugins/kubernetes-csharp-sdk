using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateFlowcontrolApiserverV1FlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateFlowcontrolApiserverV1FlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateFlowcontrolApiserverV1FlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateFlowcontrolApiserverV1FlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateFlowcontrolApiserverV1FlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateFlowcontrolApiserverV1FlowSchemaErrorResponse : IErrorResponse<CreateFlowcontrolApiserverV1FlowSchemaError>
{
    public static CreateFlowcontrolApiserverV1FlowSchemaErrorResponse Instance { get; } = new();

    private CreateFlowcontrolApiserverV1FlowSchemaErrorResponse()
    {
    }

    public Task<CreateFlowcontrolApiserverV1FlowSchemaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateFlowcontrolApiserverV1FlowSchemaError.Create(response, ct);
}
