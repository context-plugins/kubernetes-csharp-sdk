using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateAppsV1NamespacedDaemonSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateAppsV1NamespacedDaemonSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateAppsV1NamespacedDaemonSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateAppsV1NamespacedDaemonSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateAppsV1NamespacedDaemonSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateAppsV1NamespacedDaemonSetErrorResponse : IErrorResponse<CreateAppsV1NamespacedDaemonSetError>
{
    public static CreateAppsV1NamespacedDaemonSetErrorResponse Instance { get; } = new();

    private CreateAppsV1NamespacedDaemonSetErrorResponse()
    {
    }

    public Task<CreateAppsV1NamespacedDaemonSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateAppsV1NamespacedDaemonSetError.Create(response, ct);
}
