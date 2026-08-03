using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedReplicaSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedReplicaSetScaleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedReplicaSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedReplicaSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedReplicaSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedReplicaSetScaleErrorResponse : IErrorResponse<ReadAppsV1NamespacedReplicaSetScaleError>
{
    public static ReadAppsV1NamespacedReplicaSetScaleErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedReplicaSetScaleErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedReplicaSetScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedReplicaSetScaleError.Create(response, ct);
}
