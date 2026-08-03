using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedDeploymentScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedDeploymentScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedDeploymentScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedDeploymentScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedDeploymentScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedDeploymentScaleErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedDeploymentScaleError>
{
    public static ReplaceAppsV1NamespacedDeploymentScaleErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedDeploymentScaleErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedDeploymentScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceAppsV1NamespacedDeploymentScaleError.Create(response, ct);
}
