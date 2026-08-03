using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceLifecycleV1Alpha1NamespacedEvictionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceLifecycleV1Alpha1NamespacedEvictionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceLifecycleV1Alpha1NamespacedEvictionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceLifecycleV1Alpha1NamespacedEvictionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceLifecycleV1Alpha1NamespacedEvictionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceLifecycleV1Alpha1NamespacedEvictionErrorResponse : IErrorResponse<ReplaceLifecycleV1Alpha1NamespacedEvictionError>
{
    public static ReplaceLifecycleV1Alpha1NamespacedEvictionErrorResponse Instance { get; } = new();

    private ReplaceLifecycleV1Alpha1NamespacedEvictionErrorResponse()
    {
    }

    public Task<ReplaceLifecycleV1Alpha1NamespacedEvictionError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceLifecycleV1Alpha1NamespacedEvictionError.Create(response, ct);
}
