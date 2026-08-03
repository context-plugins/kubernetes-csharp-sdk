using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse : IErrorResponse<ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError>
{
    public static ReplaceLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse Instance { get; } = new();

    private ReplaceLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse()
    {
    }

    public Task<ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceLifecycleV1Alpha1NamespacedEvictionStatusError.Create(response, ct);
}
