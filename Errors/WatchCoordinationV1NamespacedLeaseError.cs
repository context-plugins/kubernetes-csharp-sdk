using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoordinationV1NamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoordinationV1NamespacedLeaseError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoordinationV1NamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoordinationV1NamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoordinationV1NamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoordinationV1NamespacedLeaseErrorResponse : IErrorResponse<WatchCoordinationV1NamespacedLeaseError>
{
    public static WatchCoordinationV1NamespacedLeaseErrorResponse Instance { get; } = new();

    private WatchCoordinationV1NamespacedLeaseErrorResponse()
    {
    }

    public Task<WatchCoordinationV1NamespacedLeaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoordinationV1NamespacedLeaseError.Create(response, ct);
}
