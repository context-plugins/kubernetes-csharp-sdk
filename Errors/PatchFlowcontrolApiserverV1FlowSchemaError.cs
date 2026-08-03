using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchFlowcontrolApiserverV1FlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchFlowcontrolApiserverV1FlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchFlowcontrolApiserverV1FlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchFlowcontrolApiserverV1FlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchFlowcontrolApiserverV1FlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchFlowcontrolApiserverV1FlowSchemaErrorResponse : IErrorResponse<PatchFlowcontrolApiserverV1FlowSchemaError>
{
    public static PatchFlowcontrolApiserverV1FlowSchemaErrorResponse Instance { get; } = new();

    private PatchFlowcontrolApiserverV1FlowSchemaErrorResponse()
    {
    }

    public Task<PatchFlowcontrolApiserverV1FlowSchemaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchFlowcontrolApiserverV1FlowSchemaError.Create(response, ct);
}
