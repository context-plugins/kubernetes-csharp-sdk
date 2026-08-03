using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAppsV1NamespacedReplicaSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAppsV1NamespacedReplicaSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAppsV1NamespacedReplicaSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAppsV1NamespacedReplicaSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAppsV1NamespacedReplicaSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAppsV1NamespacedReplicaSetErrorResponse : IErrorResponse<CreateAppsV1NamespacedReplicaSetError>
{
    public static CreateAppsV1NamespacedReplicaSetErrorResponse Instance { get; } = new();

    private CreateAppsV1NamespacedReplicaSetErrorResponse()
    {
    }

    public Task<CreateAppsV1NamespacedReplicaSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateAppsV1NamespacedReplicaSetError.Create(response, ct);
}
