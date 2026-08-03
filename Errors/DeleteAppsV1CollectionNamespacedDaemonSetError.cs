using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1CollectionNamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1CollectionNamespacedDaemonSetError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1CollectionNamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1CollectionNamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1CollectionNamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1CollectionNamespacedDaemonSetErrorResponse : IErrorResponse<DeleteAppsV1CollectionNamespacedDaemonSetError>
{
    public static DeleteAppsV1CollectionNamespacedDaemonSetErrorResponse Instance { get; } = new();

    private DeleteAppsV1CollectionNamespacedDaemonSetErrorResponse()
    {
    }

    public Task<DeleteAppsV1CollectionNamespacedDaemonSetError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1CollectionNamespacedDaemonSetError.Create(response, ct);
}
