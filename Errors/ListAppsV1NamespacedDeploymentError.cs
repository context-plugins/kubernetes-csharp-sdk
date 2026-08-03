using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListAppsV1NamespacedDeploymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListAppsV1NamespacedDeploymentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListAppsV1NamespacedDeploymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListAppsV1NamespacedDeploymentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListAppsV1NamespacedDeploymentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListAppsV1NamespacedDeploymentErrorResponse : IErrorResponse<ListAppsV1NamespacedDeploymentError>
{
    public static ListAppsV1NamespacedDeploymentErrorResponse Instance { get; } = new();

    private ListAppsV1NamespacedDeploymentErrorResponse()
    {
    }

    public Task<ListAppsV1NamespacedDeploymentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListAppsV1NamespacedDeploymentError.Create(response, ct);
}
