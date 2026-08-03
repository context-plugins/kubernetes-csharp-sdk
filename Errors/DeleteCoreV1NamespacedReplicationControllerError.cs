using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedReplicationControllerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedReplicationControllerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedReplicationControllerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedReplicationControllerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedReplicationControllerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedReplicationControllerErrorResponse : IErrorResponse<DeleteCoreV1NamespacedReplicationControllerError>
{
    public static DeleteCoreV1NamespacedReplicationControllerErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedReplicationControllerErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedReplicationControllerError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteCoreV1NamespacedReplicationControllerError.Create(response, ct);
}
