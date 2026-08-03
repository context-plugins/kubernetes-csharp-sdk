using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPodEphemeralcontainersError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPodEphemeralcontainersError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPodEphemeralcontainersError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPodEphemeralcontainersError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPodEphemeralcontainersError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPodEphemeralcontainersErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPodEphemeralcontainersError>
{
    public static ReplaceCoreV1NamespacedPodEphemeralcontainersErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPodEphemeralcontainersErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPodEphemeralcontainersError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedPodEphemeralcontainersError.Create(response, ct);
}
