using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadPolicyV1NamespacedPodDisruptionBudgetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadPolicyV1NamespacedPodDisruptionBudgetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadPolicyV1NamespacedPodDisruptionBudgetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadPolicyV1NamespacedPodDisruptionBudgetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadPolicyV1NamespacedPodDisruptionBudgetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse : IErrorResponse<ReadPolicyV1NamespacedPodDisruptionBudgetStatusError>
{
    public static ReadPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse Instance { get; } = new();

    private ReadPolicyV1NamespacedPodDisruptionBudgetStatusErrorResponse()
    {
    }

    public Task<ReadPolicyV1NamespacedPodDisruptionBudgetStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadPolicyV1NamespacedPodDisruptionBudgetStatusError.Create(response, ct);
}
