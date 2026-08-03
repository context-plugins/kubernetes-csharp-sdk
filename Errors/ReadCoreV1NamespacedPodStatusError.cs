using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedPodStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedPodStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedPodStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedPodStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedPodStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedPodStatusErrorResponse : IErrorResponse<ReadCoreV1NamespacedPodStatusError>
{
    public static ReadCoreV1NamespacedPodStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedPodStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedPodStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedPodStatusError.Create(response, ct);
}
