using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedServiceAccountError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedServiceAccountErrorResponse : IErrorResponse<PatchCoreV1NamespacedServiceAccountError>
{
    public static PatchCoreV1NamespacedServiceAccountErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedServiceAccountErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedServiceAccountError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedServiceAccountError.Create(response, ct);
}
