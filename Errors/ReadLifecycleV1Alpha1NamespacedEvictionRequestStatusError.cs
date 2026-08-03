using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusErrorResponse : IErrorResponse<ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError>
{
    public static ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusErrorResponse Instance { get; } = new();

    private ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusErrorResponse()
    {
    }

    public Task<ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadLifecycleV1Alpha1NamespacedEvictionRequestStatusError.Create(response, ct);
}
