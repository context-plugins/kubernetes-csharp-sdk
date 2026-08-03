using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedReplicaSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedReplicaSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedReplicaSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedReplicaSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedReplicaSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedReplicaSetStatusErrorResponse : IErrorResponse<ReadAppsV1NamespacedReplicaSetStatusError>
{
    public static ReadAppsV1NamespacedReplicaSetStatusErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedReplicaSetStatusErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedReplicaSetStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedReplicaSetStatusError.Create(response, ct);
}
