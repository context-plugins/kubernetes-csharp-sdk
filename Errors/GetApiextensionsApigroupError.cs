using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetApiextensionsApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiextensionsApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiextensionsApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiextensionsApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetApiextensionsApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetApiextensionsApigroupErrorResponse : IErrorResponse<GetApiextensionsApigroupError>
{
    public static GetApiextensionsApigroupErrorResponse Instance { get; } = new();

    private GetApiextensionsApigroupErrorResponse()
    {
    }

    public Task<GetApiextensionsApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetApiextensionsApigroupError.Create(response, ct);
}
