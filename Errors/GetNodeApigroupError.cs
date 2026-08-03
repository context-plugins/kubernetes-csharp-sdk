using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetNodeApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetNodeApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetNodeApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetNodeApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetNodeApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetNodeApigroupErrorResponse : IErrorResponse<GetNodeApigroupError>
{
    public static GetNodeApigroupErrorResponse Instance { get; } = new();

    private GetNodeApigroupErrorResponse()
    {
    }

    public Task<GetNodeApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetNodeApigroupError.Create(response, ct);
}
