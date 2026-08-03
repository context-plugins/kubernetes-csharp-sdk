using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedReplicationControllerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedReplicationControllerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedReplicationControllerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedReplicationControllerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedReplicationControllerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedReplicationControllerErrorResponse : IErrorResponse<ListCoreV1NamespacedReplicationControllerError>
{
    public static ListCoreV1NamespacedReplicationControllerErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedReplicationControllerErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedReplicationControllerError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1NamespacedReplicationControllerError.Create(response, ct);
}
