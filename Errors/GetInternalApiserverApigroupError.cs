using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetInternalApiserverApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetInternalApiserverApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetInternalApiserverApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetInternalApiserverApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetInternalApiserverApigroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetInternalApiserverApigroupErrorResponse : IErrorResponse<GetInternalApiserverApigroupError>
{
    public static GetInternalApiserverApigroupErrorResponse Instance { get; } = new();

    private GetInternalApiserverApigroupErrorResponse()
    {
    }

    public Task<GetInternalApiserverApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetInternalApiserverApigroupError.Create(response, ct);
}
