using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedServiceAccountError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedServiceAccountErrorResponse : IErrorResponse<WatchCoreV1NamespacedServiceAccountError>
{
    public static WatchCoreV1NamespacedServiceAccountErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedServiceAccountErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedServiceAccountError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespacedServiceAccountError.Create(response, ct);
}
