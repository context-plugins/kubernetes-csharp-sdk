using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoordinationV1NamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoordinationV1NamespacedLeaseError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoordinationV1NamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoordinationV1NamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoordinationV1NamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoordinationV1NamespacedLeaseErrorResponse : IErrorResponse<ReadCoordinationV1NamespacedLeaseError>
{
    public static ReadCoordinationV1NamespacedLeaseErrorResponse Instance { get; } = new();

    private ReadCoordinationV1NamespacedLeaseErrorResponse()
    {
    }

    public Task<ReadCoordinationV1NamespacedLeaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoordinationV1NamespacedLeaseError.Create(response, ct);
}
