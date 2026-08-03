using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedReplicationControllerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedReplicationControllerError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedReplicationControllerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedReplicationControllerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedReplicationControllerError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedReplicationControllerErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedReplicationControllerError>
{
    public static ReplaceCoreV1NamespacedReplicationControllerErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedReplicationControllerErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedReplicationControllerError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedReplicationControllerError.Create(response, ct);
}
