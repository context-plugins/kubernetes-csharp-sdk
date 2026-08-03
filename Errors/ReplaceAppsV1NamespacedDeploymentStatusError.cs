using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedDeploymentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedDeploymentStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedDeploymentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedDeploymentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedDeploymentStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedDeploymentStatusErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedDeploymentStatusError>
{
    public static ReplaceAppsV1NamespacedDeploymentStatusErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedDeploymentStatusErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedDeploymentStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceAppsV1NamespacedDeploymentStatusError.Create(response, ct);
}
