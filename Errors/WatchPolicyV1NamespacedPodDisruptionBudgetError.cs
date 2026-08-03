using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchPolicyV1NamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchPolicyV1NamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchPolicyV1NamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchPolicyV1NamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchPolicyV1NamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<WatchPolicyV1NamespacedPodDisruptionBudgetError>
{
    public static WatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private WatchPolicyV1NamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<WatchPolicyV1NamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchPolicyV1NamespacedPodDisruptionBudgetError.Create(response, ct);
}
