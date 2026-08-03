using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadLifecycleV1Alpha1NamespacedEvictionRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadLifecycleV1Alpha1NamespacedEvictionRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadLifecycleV1Alpha1NamespacedEvictionRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadLifecycleV1Alpha1NamespacedEvictionRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadLifecycleV1Alpha1NamespacedEvictionRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse : IErrorResponse<ReadLifecycleV1Alpha1NamespacedEvictionRequestError>
{
    public static ReadLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse Instance { get; } = new();

    private ReadLifecycleV1Alpha1NamespacedEvictionRequestErrorResponse()
    {
    }

    public Task<ReadLifecycleV1Alpha1NamespacedEvictionRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadLifecycleV1Alpha1NamespacedEvictionRequestError.Create(response, ct);
}
