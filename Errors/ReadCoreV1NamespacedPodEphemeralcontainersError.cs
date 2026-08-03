using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedPodEphemeralcontainersError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedPodEphemeralcontainersError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedPodEphemeralcontainersError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedPodEphemeralcontainersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedPodEphemeralcontainersError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedPodEphemeralcontainersErrorResponse : IErrorResponse<ReadCoreV1NamespacedPodEphemeralcontainersError>
{
    public static ReadCoreV1NamespacedPodEphemeralcontainersErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedPodEphemeralcontainersErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedPodEphemeralcontainersError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCoreV1NamespacedPodEphemeralcontainersError.Create(response, ct);
}
