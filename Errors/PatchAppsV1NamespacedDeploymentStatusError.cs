using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedDeploymentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedDeploymentStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedDeploymentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedDeploymentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedDeploymentStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedDeploymentStatusErrorResponse : IErrorResponse<PatchAppsV1NamespacedDeploymentStatusError>
{
    public static PatchAppsV1NamespacedDeploymentStatusErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedDeploymentStatusErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedDeploymentStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchAppsV1NamespacedDeploymentStatusError.Create(response, ct);
}
