using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedReplicationControllerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedReplicationControllerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedReplicationControllerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedReplicationControllerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedReplicationControllerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedReplicationControllerStatusErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedReplicationControllerStatusError>
{
    public static ReplaceCoreV1NamespacedReplicationControllerStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedReplicationControllerStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedReplicationControllerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedReplicationControllerStatusError.Create(response, ct);
}
