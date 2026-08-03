using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1CollectionNamespacedDeploymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1CollectionNamespacedDeploymentError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1CollectionNamespacedDeploymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1CollectionNamespacedDeploymentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1CollectionNamespacedDeploymentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1CollectionNamespacedDeploymentErrorResponse : IErrorResponse<DeleteAppsV1CollectionNamespacedDeploymentError>
{
    public static DeleteAppsV1CollectionNamespacedDeploymentErrorResponse Instance { get; } = new();

    private DeleteAppsV1CollectionNamespacedDeploymentErrorResponse()
    {
    }

    public Task<DeleteAppsV1CollectionNamespacedDeploymentError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1CollectionNamespacedDeploymentError.Create(response, ct);
}
