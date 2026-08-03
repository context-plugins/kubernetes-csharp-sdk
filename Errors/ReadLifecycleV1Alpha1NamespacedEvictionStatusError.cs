using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadLifecycleV1Alpha1NamespacedEvictionStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadLifecycleV1Alpha1NamespacedEvictionStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadLifecycleV1Alpha1NamespacedEvictionStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadLifecycleV1Alpha1NamespacedEvictionStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadLifecycleV1Alpha1NamespacedEvictionStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse : IErrorResponse<ReadLifecycleV1Alpha1NamespacedEvictionStatusError>
{
    public static ReadLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse Instance { get; } = new();

    private ReadLifecycleV1Alpha1NamespacedEvictionStatusErrorResponse()
    {
    }

    public Task<ReadLifecycleV1Alpha1NamespacedEvictionStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadLifecycleV1Alpha1NamespacedEvictionStatusError.Create(response, ct);
}
