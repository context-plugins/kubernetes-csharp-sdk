using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchPolicyV1NamespacedPodDisruptionBudgetListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchPolicyV1NamespacedPodDisruptionBudgetListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchPolicyV1NamespacedPodDisruptionBudgetListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchPolicyV1NamespacedPodDisruptionBudgetListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchPolicyV1NamespacedPodDisruptionBudgetListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchPolicyV1NamespacedPodDisruptionBudgetListErrorResponse : IErrorResponse<WatchPolicyV1NamespacedPodDisruptionBudgetListError>
{
    public static WatchPolicyV1NamespacedPodDisruptionBudgetListErrorResponse Instance { get; } = new();

    private WatchPolicyV1NamespacedPodDisruptionBudgetListErrorResponse()
    {
    }

    public Task<WatchPolicyV1NamespacedPodDisruptionBudgetListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchPolicyV1NamespacedPodDisruptionBudgetListError.Create(response, ct);
}
