using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreatePolicyV1NamespacedPodDisruptionBudgetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreatePolicyV1NamespacedPodDisruptionBudgetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreatePolicyV1NamespacedPodDisruptionBudgetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreatePolicyV1NamespacedPodDisruptionBudgetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreatePolicyV1NamespacedPodDisruptionBudgetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreatePolicyV1NamespacedPodDisruptionBudgetErrorResponse : IErrorResponse<CreatePolicyV1NamespacedPodDisruptionBudgetError>
{
    public static CreatePolicyV1NamespacedPodDisruptionBudgetErrorResponse Instance { get; } = new();

    private CreatePolicyV1NamespacedPodDisruptionBudgetErrorResponse()
    {
    }

    public Task<CreatePolicyV1NamespacedPodDisruptionBudgetError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreatePolicyV1NamespacedPodDisruptionBudgetError.Create(response, ct);
}
