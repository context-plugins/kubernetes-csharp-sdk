using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetApiversionsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiversionsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiversionsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiversionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetApiversionsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetApiversionsErrorResponse : IErrorResponse<GetApiversionsError>
{
    public static GetApiversionsErrorResponse Instance { get; } = new();

    private GetApiversionsErrorResponse()
    {
    }

    public Task<GetApiversionsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetApiversionsError.Create(response, ct);
}
