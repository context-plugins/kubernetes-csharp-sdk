using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedReplicationControllerStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedReplicationControllerStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedReplicationControllerStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedReplicationControllerStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedReplicationControllerStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedReplicationControllerStatusErrorResponse : IErrorResponse<ReadCoreV1NamespacedReplicationControllerStatusError>
{
    public static ReadCoreV1NamespacedReplicationControllerStatusErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedReplicationControllerStatusErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedReplicationControllerStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCoreV1NamespacedReplicationControllerStatusError.Create(response, ct);
}
