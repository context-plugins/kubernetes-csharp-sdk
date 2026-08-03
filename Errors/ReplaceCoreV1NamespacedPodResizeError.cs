using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPodResizeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPodResizeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPodResizeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPodResizeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPodResizeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPodResizeErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPodResizeError>
{
    public static ReplaceCoreV1NamespacedPodResizeErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPodResizeErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPodResizeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedPodResizeError.Create(response, ct);
}
