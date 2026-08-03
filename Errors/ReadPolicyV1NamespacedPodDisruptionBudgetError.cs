using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadPolicyV1NamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadPolicyV1NamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadPolicyV1NamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadPolicyV1NamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadPolicyV1NamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadPolicyV1NamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<ReadPolicyV1NamespacedPodDisruptionBudgetError>
{
    public static ReadPolicyV1NamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private ReadPolicyV1NamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<ReadPolicyV1NamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadPolicyV1NamespacedPodDisruptionBudgetError.Create(response, ct);
}
