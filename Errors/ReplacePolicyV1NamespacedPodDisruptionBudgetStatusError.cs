using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplacePolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse : IErrorResponse<ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError>
{
    public static ReplacePolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse Instance { get; } = new();

    private ReplacePolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse()
    {
    }

    public Task<ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplacePolicyV1NamespacedPodDisruptionBudgetStatusError.Create(response, ct);
}
