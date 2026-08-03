using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedDeploymentScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedDeploymentScaleError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedDeploymentScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedDeploymentScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedDeploymentScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedDeploymentScaleErrorResponse : IErrorResponse<ReadAppsV1NamespacedDeploymentScaleError>
{
    public static ReadAppsV1NamespacedDeploymentScaleErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedDeploymentScaleErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedDeploymentScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedDeploymentScaleError.Create(response, ct);
}
