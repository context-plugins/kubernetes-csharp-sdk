using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesErrorResponse : IErrorResponse<ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError>
{
    public static ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesErrorResponse Instance { get; } = new();

    private ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesErrorResponse()
    {
    }

    public Task<ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListAutoscalingV2HorizontalPodAutoscalerForAllNamespacesError.Create(response, ct);
}
