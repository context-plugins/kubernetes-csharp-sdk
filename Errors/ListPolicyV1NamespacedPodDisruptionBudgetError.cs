using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListPolicyV1NamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListPolicyV1NamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListPolicyV1NamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListPolicyV1NamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListPolicyV1NamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListPolicyV1NamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<ListPolicyV1NamespacedPodDisruptionBudgetError>
{
    public static ListPolicyV1NamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private ListPolicyV1NamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<ListPolicyV1NamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListPolicyV1NamespacedPodDisruptionBudgetError.Create(response, ct);
}
