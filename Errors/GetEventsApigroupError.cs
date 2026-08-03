using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetEventsApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetEventsApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetEventsApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetEventsApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetEventsApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetEventsApigroupErrorResponse : IErrorResponse<GetEventsApigroupError>
{
    public static GetEventsApigroupErrorResponse Instance { get; } = new();

    private GetEventsApigroupErrorResponse()
    {
    }

    public Task<GetEventsApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetEventsApigroupError.Create(response, ct);
}
