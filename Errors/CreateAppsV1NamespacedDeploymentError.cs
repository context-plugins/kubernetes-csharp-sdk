using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAppsV1NamespacedDeploymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAppsV1NamespacedDeploymentError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAppsV1NamespacedDeploymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAppsV1NamespacedDeploymentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAppsV1NamespacedDeploymentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAppsV1NamespacedDeploymentErrorResponse : IErrorResponse<CreateAppsV1NamespacedDeploymentError>
{
    public static CreateAppsV1NamespacedDeploymentErrorResponse Instance { get; } = new();

    private CreateAppsV1NamespacedDeploymentErrorResponse()
    {
    }

    public Task<CreateAppsV1NamespacedDeploymentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateAppsV1NamespacedDeploymentError.Create(response, ct);
}
