using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetFlowcontrolApiserverApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetFlowcontrolApiserverApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetFlowcontrolApiserverApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetFlowcontrolApiserverApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetFlowcontrolApiserverApigroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetFlowcontrolApiserverApigroupErrorResponse : IErrorResponse<GetFlowcontrolApiserverApigroupError>
{
    public static GetFlowcontrolApiserverApigroupErrorResponse Instance { get; } = new();

    private GetFlowcontrolApiserverApigroupErrorResponse()
    {
    }

    public Task<GetFlowcontrolApiserverApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetFlowcontrolApiserverApigroupError.Create(response, ct);
}
