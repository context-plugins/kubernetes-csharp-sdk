using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ConnectCoreV1GetNodeProxyWithPathError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ConnectCoreV1GetNodeProxyWithPathError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ConnectCoreV1GetNodeProxyWithPathError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ConnectCoreV1GetNodeProxyWithPathError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ConnectCoreV1GetNodeProxyWithPathError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ConnectCoreV1GetNodeProxyWithPathErrorResponse : IErrorResponse<ConnectCoreV1GetNodeProxyWithPathError>
{
    public static ConnectCoreV1GetNodeProxyWithPathErrorResponse Instance { get; } = new();

    private ConnectCoreV1GetNodeProxyWithPathErrorResponse()
    {
    }

    public Task<ConnectCoreV1GetNodeProxyWithPathError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ConnectCoreV1GetNodeProxyWithPathError.Create(response, ct);
}
