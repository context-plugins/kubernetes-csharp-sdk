using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAppsApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAppsApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAppsApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAppsApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAppsApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAppsApigroupErrorResponse : IErrorResponse<GetAppsApigroupError>
{
    public static GetAppsApigroupErrorResponse Instance { get; } = new();

    private GetAppsApigroupErrorResponse()
    {
    }

    public Task<GetAppsApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAppsApigroupError.Create(response, ct);
}
