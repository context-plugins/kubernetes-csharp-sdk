using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchFlowcontrolApiserverV1FlowSchemaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchFlowcontrolApiserverV1FlowSchemaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchFlowcontrolApiserverV1FlowSchemaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchFlowcontrolApiserverV1FlowSchemaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchFlowcontrolApiserverV1FlowSchemaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchFlowcontrolApiserverV1FlowSchemaErrorResponse : IErrorResponse<WatchFlowcontrolApiserverV1FlowSchemaError>
{
    public static WatchFlowcontrolApiserverV1FlowSchemaErrorResponse Instance { get; } = new();

    private WatchFlowcontrolApiserverV1FlowSchemaErrorResponse()
    {
    }

    public Task<WatchFlowcontrolApiserverV1FlowSchemaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchFlowcontrolApiserverV1FlowSchemaError.Create(response, ct);
}
