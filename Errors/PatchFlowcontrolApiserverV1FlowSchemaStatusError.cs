using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchFlowcontrolApiserverV1FlowSchemaStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchFlowcontrolApiserverV1FlowSchemaStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchFlowcontrolApiserverV1FlowSchemaStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchFlowcontrolApiserverV1FlowSchemaStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchFlowcontrolApiserverV1FlowSchemaStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchFlowcontrolApiserverV1FlowSchemaStatusErrorResponse : IErrorResponse<PatchFlowcontrolApiserverV1FlowSchemaStatusError>
{
    public static PatchFlowcontrolApiserverV1FlowSchemaStatusErrorResponse Instance { get; } = new();

    private PatchFlowcontrolApiserverV1FlowSchemaStatusErrorResponse()
    {
    }

    public Task<PatchFlowcontrolApiserverV1FlowSchemaStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchFlowcontrolApiserverV1FlowSchemaStatusError.Create(response, ct);
}
