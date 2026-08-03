using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1PatchNodeProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1PatchNodeProxyWithPathError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1PatchNodeProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1PatchNodeProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1PatchNodeProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1PatchNodeProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1PatchNodeProxyWithPathError>
{
    public static ConnectCoreV1PatchNodeProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1PatchNodeProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1PatchNodeProxyWithPathError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1PatchNodeProxyWithPathError.Create(response, ct);
}
