using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedDeploymentStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedDeploymentStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedDeploymentStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedDeploymentStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedDeploymentStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedDeploymentStatusErrorResponse : IErrorResponse<ReadAppsV1NamespacedDeploymentStatusError>
{
    public static ReadAppsV1NamespacedDeploymentStatusErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedDeploymentStatusErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedDeploymentStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedDeploymentStatusError.Create(response, ct);
}
