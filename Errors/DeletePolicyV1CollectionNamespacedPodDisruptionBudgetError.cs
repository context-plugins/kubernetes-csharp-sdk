using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeletePolicyV1CollectionNamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError>
{
    public static DeletePolicyV1CollectionNamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private DeletePolicyV1CollectionNamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeletePolicyV1CollectionNamespacedPodDisruptionBudgetError.Create(response, ct);
}
