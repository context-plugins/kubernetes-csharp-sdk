using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchPolicyV1PodDisruptionBudgetListForAllNamespacesErrorResponse : IErrorResponse<WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError>
{
    public static WatchPolicyV1PodDisruptionBudgetListForAllNamespacesErrorResponse Instance { get; } = new();

    private WatchPolicyV1PodDisruptionBudgetListForAllNamespacesErrorResponse()
    {
    }

    public Task<WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchPolicyV1PodDisruptionBudgetListForAllNamespacesError.Create(response, ct);
}
