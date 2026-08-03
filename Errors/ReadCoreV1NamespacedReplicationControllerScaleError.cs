using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedReplicationControllerScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedReplicationControllerScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedReplicationControllerScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedReplicationControllerScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedReplicationControllerScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedReplicationControllerScaleErrorResponse : IErrorResponse<ReadCoreV1NamespacedReplicationControllerScaleError>
{
    public static ReadCoreV1NamespacedReplicationControllerScaleErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedReplicationControllerScaleErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedReplicationControllerScaleError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCoreV1NamespacedReplicationControllerScaleError.Create(response, ct);
}
