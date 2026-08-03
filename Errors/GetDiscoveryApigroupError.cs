using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetDiscoveryApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetDiscoveryApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetDiscoveryApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetDiscoveryApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetDiscoveryApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetDiscoveryApigroupErrorResponse : IErrorResponse<GetDiscoveryApigroupError>
{
    public static GetDiscoveryApigroupErrorResponse Instance { get; } = new();

    private GetDiscoveryApigroupErrorResponse()
    {
    }

    public Task<GetDiscoveryApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetDiscoveryApigroupError.Create(response, ct);
}
