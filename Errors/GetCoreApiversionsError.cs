using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCoreApiversionsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCoreApiversionsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCoreApiversionsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCoreApiversionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCoreApiversionsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCoreApiversionsErrorResponse : IErrorResponse<GetCoreApiversionsError>
{
    public static GetCoreApiversionsErrorResponse Instance { get; } = new();

    private GetCoreApiversionsErrorResponse()
    {
    }

    public Task<GetCoreApiversionsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCoreApiversionsError.Create(response, ct);
}
