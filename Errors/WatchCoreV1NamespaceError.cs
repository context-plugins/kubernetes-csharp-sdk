using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCoreV1NamespaceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCoreV1NamespaceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCoreV1NamespaceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCoreV1NamespaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCoreV1NamespaceError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCoreV1NamespaceErrorResponse : IErrorResponse<WatchCoreV1NamespaceError>
{
    public static WatchCoreV1NamespaceErrorResponse Instance { get; } = new();

    private WatchCoreV1NamespaceErrorResponse()
    {
    }

    public Task<WatchCoreV1NamespaceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WatchCoreV1NamespaceError.Create(response, ct);
}
