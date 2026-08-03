using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerErrorResponse : IErrorResponse<DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError>
{
    public static DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerErrorResponse Instance { get; } = new();

    private DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerErrorResponse()
    {
    }

    public Task<DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteAutoscalingV1CollectionNamespacedHorizontalPodAutoscalerError.Create(response, ct);
}
