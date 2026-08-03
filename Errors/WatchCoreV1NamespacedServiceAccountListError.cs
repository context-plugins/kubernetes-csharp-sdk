using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespacedServiceAccountListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespacedServiceAccountListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespacedServiceAccountListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespacedServiceAccountListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespacedServiceAccountListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespacedServiceAccountListErrorResponse : IErrorResponse<WatchCoreV1NamespacedServiceAccountListError>
{
    public static WatchCoreV1NamespacedServiceAccountListErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespacedServiceAccountListErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespacedServiceAccountListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCoreV1NamespacedServiceAccountListError.Create(response, ct);
}
