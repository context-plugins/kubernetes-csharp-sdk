using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchLifecycleV1Alpha1NamespacedEvictionRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchLifecycleV1Alpha1NamespacedEvictionRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchLifecycleV1Alpha1NamespacedEvictionRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchLifecycleV1Alpha1NamespacedEvictionRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchLifecycleV1Alpha1NamespacedEvictionRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse : IErrorResponse<PatchLifecycleV1Alpha1NamespacedEvictionRequestError>
{
    public static PatchLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse Instance { get; } = new();

    private PatchLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse()
    {
    }

    public Task<PatchLifecycleV1Alpha1NamespacedEvictionRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchLifecycleV1Alpha1NamespacedEvictionRequestError.Create(response, ct);
}
