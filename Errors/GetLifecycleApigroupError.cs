using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetLifecycleApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetLifecycleApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetLifecycleApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetLifecycleApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetLifecycleApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetLifecycleApigroupErrorResponse : IErrorResponse<GetLifecycleApigroupError>
{
    public static GetLifecycleApigroupErrorResponse Instance { get; } = new();

    private GetLifecycleApigroupErrorResponse()
    {
    }

    public Task<GetLifecycleApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetLifecycleApigroupError.Create(response, ct);
}
