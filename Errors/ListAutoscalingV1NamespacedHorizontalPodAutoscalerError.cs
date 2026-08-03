using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAutoscalingV1NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAutoscalingV1NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAutoscalingV1NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAutoscalingV1NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAutoscalingV1NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<ListAutoscalingV1NamespacedHorizontalPodAutoscalerError>
{
    public static ListAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private ListAutoscalingV1NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<ListAutoscalingV1NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListAutoscalingV1NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
