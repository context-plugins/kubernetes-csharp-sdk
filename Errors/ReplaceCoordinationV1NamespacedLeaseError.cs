using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoordinationV1NamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoordinationV1NamespacedLeaseError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoordinationV1NamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoordinationV1NamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoordinationV1NamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoordinationV1NamespacedLeaseErrorResponse : IErrorResponse<ReplaceCoordinationV1NamespacedLeaseError>
{
    public static ReplaceCoordinationV1NamespacedLeaseErrorResponse Instance { get; } = new();

    private ReplaceCoordinationV1NamespacedLeaseErrorResponse()
    {
    }

    public Task<ReplaceCoordinationV1NamespacedLeaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoordinationV1NamespacedLeaseError.Create(response, ct);
}
