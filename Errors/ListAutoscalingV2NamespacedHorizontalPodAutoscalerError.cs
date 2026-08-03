using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAutoscalingV2NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAutoscalingV2NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAutoscalingV2NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAutoscalingV2NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAutoscalingV2NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<ListAutoscalingV2NamespacedHorizontalPodAutoscalerError>
{
    public static ListAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private ListAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<ListAutoscalingV2NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListAutoscalingV2NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
