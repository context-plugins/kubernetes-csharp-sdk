using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError>
{
    public static CreateAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private CreateAutoscalingV2NamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateAutoscalingV2NamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
