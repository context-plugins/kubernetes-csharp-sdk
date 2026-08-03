using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesErrorResponse : IErrorResponse<ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError>
{
    public static ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListAutoscalingV1HorizontalPodAutoscalerForAllNamespacesError.Create(response, ct);
}
