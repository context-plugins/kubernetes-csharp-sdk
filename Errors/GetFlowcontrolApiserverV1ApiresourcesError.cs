using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetFlowcontrolApiserverV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetFlowcontrolApiserverV1ApiresourcesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetFlowcontrolApiserverV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetFlowcontrolApiserverV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetFlowcontrolApiserverV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetFlowcontrolApiserverV1ApiresourcesErrorResponse : IErrorResponse<GetFlowcontrolApiserverV1ApiresourcesError>
{
    public static GetFlowcontrolApiserverV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetFlowcontrolApiserverV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetFlowcontrolApiserverV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetFlowcontrolApiserverV1ApiresourcesError.Create(response, ct);
}
