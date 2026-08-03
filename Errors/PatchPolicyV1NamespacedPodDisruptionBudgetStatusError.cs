using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchPolicyV1NamespacedPodDisruptionBudgetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchPolicyV1NamespacedPodDisruptionBudgetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchPolicyV1NamespacedPodDisruptionBudgetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchPolicyV1NamespacedPodDisruptionBudgetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchPolicyV1NamespacedPodDisruptionBudgetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse : IErrorResponse<PatchPolicyV1NamespacedPodDisruptionBudgetStatusError>
{
    public static PatchPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse Instance { get; } = new();

    private PatchPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse()
    {
    }

    public Task<PatchPolicyV1NamespacedPodDisruptionBudgetStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchPolicyV1NamespacedPodDisruptionBudgetStatusError.Create(response, ct);
}
