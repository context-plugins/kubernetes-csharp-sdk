using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchPolicyV1NamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchPolicyV1NamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchPolicyV1NamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchPolicyV1NamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchPolicyV1NamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<PatchPolicyV1NamespacedPodDisruptionBudgetError>
{
    public static PatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private PatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<PatchPolicyV1NamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchPolicyV1NamespacedPodDisruptionBudgetError.Create(response, ct);
}
