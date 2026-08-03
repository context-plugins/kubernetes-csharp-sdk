using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError>
{
    public static DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAutoscalingV2CollectionNamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
