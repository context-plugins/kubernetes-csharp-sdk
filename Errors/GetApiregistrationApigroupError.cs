using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetApiregistrationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiregistrationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiregistrationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiregistrationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetApiregistrationApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetApiregistrationApigroupErrorResponse : IErrorResponse<GetApiregistrationApigroupError>
{
    public static GetApiregistrationApigroupErrorResponse Instance { get; } = new();

    private GetApiregistrationApigroupErrorResponse()
    {
    }

    public Task<GetApiregistrationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetApiregistrationApigroupError.Create(response, ct);
}
