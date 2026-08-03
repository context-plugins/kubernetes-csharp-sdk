using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoordinationV1NamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoordinationV1NamespacedLeaseError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoordinationV1NamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoordinationV1NamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoordinationV1NamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoordinationV1NamespacedLeaseErrorResponse : IErrorResponse<DeleteCoordinationV1NamespacedLeaseError>
{
    public static DeleteCoordinationV1NamespacedLeaseErrorResponse Instance { get; } = new();

    private DeleteCoordinationV1NamespacedLeaseErrorResponse()
    {
    }

    public Task<DeleteCoordinationV1NamespacedLeaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoordinationV1NamespacedLeaseError.Create(response, ct);
}
