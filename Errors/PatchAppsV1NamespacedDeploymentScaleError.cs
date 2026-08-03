using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedDeploymentScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedDeploymentScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedDeploymentScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedDeploymentScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedDeploymentScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedDeploymentScaleErrorResponse : IErrorResponse<PatchAppsV1NamespacedDeploymentScaleError>
{
    public static PatchAppsV1NamespacedDeploymentScaleErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedDeploymentScaleErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedDeploymentScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedDeploymentScaleError.Create(response, ct);
}
