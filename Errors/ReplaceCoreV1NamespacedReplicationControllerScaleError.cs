using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedReplicationControllerScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedReplicationControllerScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedReplicationControllerScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedReplicationControllerScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedReplicationControllerScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedReplicationControllerScaleErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedReplicationControllerScaleError>
{
    public static ReplaceCoreV1NamespacedReplicationControllerScaleErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedReplicationControllerScaleErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedReplicationControllerScaleError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedReplicationControllerScaleError.Create(response, ct);
}
