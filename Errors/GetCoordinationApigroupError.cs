using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCoordinationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCoordinationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCoordinationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCoordinationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCoordinationApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCoordinationApigroupErrorResponse : IErrorResponse<GetCoordinationApigroupError>
{
    public static GetCoordinationApigroupErrorResponse Instance { get; } = new();

    private GetCoordinationApigroupErrorResponse()
    {
    }

    public Task<GetCoordinationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCoordinationApigroupError.Create(response, ct);
}
