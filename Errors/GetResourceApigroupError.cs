using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetResourceApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetResourceApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetResourceApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetResourceApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetResourceApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetResourceApigroupErrorResponse : IErrorResponse<GetResourceApigroupError>
{
    public static GetResourceApigroupErrorResponse Instance { get; } = new();

    private GetResourceApigroupErrorResponse()
    {
    }

    public Task<GetResourceApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetResourceApigroupError.Create(response, ct);
}
