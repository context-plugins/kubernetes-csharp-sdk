using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchFlowcontrolApiserverV1FlowSchemaListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchFlowcontrolApiserverV1FlowSchemaListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchFlowcontrolApiserverV1FlowSchemaListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchFlowcontrolApiserverV1FlowSchemaListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchFlowcontrolApiserverV1FlowSchemaListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchFlowcontrolApiserverV1FlowSchemaListErrorResponse : IErrorResponse<WatchFlowcontrolApiserverV1FlowSchemaListError>
{
    public static WatchFlowcontrolApiserverV1FlowSchemaListErrorResponse Instance { get; } = new();

    private WatchFlowcontrolApiserverV1FlowSchemaListErrorResponse()
    {
    }

    public Task<WatchFlowcontrolApiserverV1FlowSchemaListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchFlowcontrolApiserverV1FlowSchemaListError.Create(response, ct);
}
