using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1NamespacedDeploymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1NamespacedDeploymentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1NamespacedDeploymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1NamespacedDeploymentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1NamespacedDeploymentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1NamespacedDeploymentErrorResponse : IErrorResponse<DeleteAppsV1NamespacedDeploymentError>
{
    public static DeleteAppsV1NamespacedDeploymentErrorResponse Instance { get; } = new();

    private DeleteAppsV1NamespacedDeploymentErrorResponse()
    {
    }

    public Task<DeleteAppsV1NamespacedDeploymentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteAppsV1NamespacedDeploymentError.Create(response, ct);
}
