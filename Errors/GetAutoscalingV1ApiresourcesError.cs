using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAutoscalingV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAutoscalingV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAutoscalingV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAutoscalingV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAutoscalingV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAutoscalingV1ApiresourcesErrorResponse : IErrorResponse<GetAutoscalingV1ApiresourcesError>
{
    public static GetAutoscalingV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetAutoscalingV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetAutoscalingV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAutoscalingV1ApiresourcesError.Create(response, ct);
}
