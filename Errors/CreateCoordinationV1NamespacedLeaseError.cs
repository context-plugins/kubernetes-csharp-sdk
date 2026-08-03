using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoordinationV1NamespacedLeaseError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoordinationV1NamespacedLeaseError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoordinationV1NamespacedLeaseError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoordinationV1NamespacedLeaseError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoordinationV1NamespacedLeaseError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoordinationV1NamespacedLeaseErrorResponse : IErrorResponse<CreateCoordinationV1NamespacedLeaseError>
{
    public static CreateCoordinationV1NamespacedLeaseErrorResponse Instance { get; } = new();

    private CreateCoordinationV1NamespacedLeaseErrorResponse()
    {
    }

    public Task<CreateCoordinationV1NamespacedLeaseError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoordinationV1NamespacedLeaseError.Create(response, ct);
}
