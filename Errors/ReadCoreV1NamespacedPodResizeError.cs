using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedPodResizeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedPodResizeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedPodResizeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedPodResizeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedPodResizeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedPodResizeErrorResponse : IErrorResponse<ReadCoreV1NamespacedPodResizeError>
{
    public static ReadCoreV1NamespacedPodResizeErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedPodResizeErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedPodResizeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedPodResizeError.Create(response, ct);
}
