using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetSchedulingApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetSchedulingApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetSchedulingApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetSchedulingApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetSchedulingApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetSchedulingApigroupErrorResponse : IErrorResponse<GetSchedulingApigroupError>
{
    public static GetSchedulingApigroupErrorResponse Instance { get; } = new();

    private GetSchedulingApigroupErrorResponse()
    {
    }

    public Task<GetSchedulingApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetSchedulingApigroupError.Create(response, ct);
}
