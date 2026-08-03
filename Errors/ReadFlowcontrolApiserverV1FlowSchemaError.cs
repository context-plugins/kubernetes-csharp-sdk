using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadFlowcontrolApiserverV1FlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadFlowcontrolApiserverV1FlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadFlowcontrolApiserverV1FlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadFlowcontrolApiserverV1FlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadFlowcontrolApiserverV1FlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadFlowcontrolApiserverV1FlowSchemaErrorResponse : IErrorResponse<ReadFlowcontrolApiserverV1FlowSchemaError>
{
    public static ReadFlowcontrolApiserverV1FlowSchemaErrorResponse Instance { get; } = new();

    private ReadFlowcontrolApiserverV1FlowSchemaErrorResponse()
    {
    }

    public Task<ReadFlowcontrolApiserverV1FlowSchemaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadFlowcontrolApiserverV1FlowSchemaError.Create(response, ct);
}
