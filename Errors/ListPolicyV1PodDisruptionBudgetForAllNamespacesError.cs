using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListPolicyV1PodDisruptionBudgetForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListPolicyV1PodDisruptionBudgetForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListPolicyV1PodDisruptionBudgetForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListPolicyV1PodDisruptionBudgetForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListPolicyV1PodDisruptionBudgetForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListPolicyV1PodDisruptionBudgetForAllNamespacesErrorResponse : IErrorResponse<ListPolicyV1PodDisruptionBudgetForAllNamespacesError>
{
    public static ListPolicyV1PodDisruptionBudgetForAllNamespacesErrorResponse Instance { get; } = new();

    private ListPolicyV1PodDisruptionBudgetForAllNamespacesErrorResponse()
    {
    }

    public Task<ListPolicyV1PodDisruptionBudgetForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListPolicyV1PodDisruptionBudgetForAllNamespacesError.Create(response, ct);
}
