using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetApiextensionsV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiextensionsV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiextensionsV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiextensionsV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetApiextensionsV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetApiextensionsV1ApiresourcesErrorResponse : IErrorResponse<GetApiextensionsV1ApiresourcesError>
{
    public static GetApiextensionsV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetApiextensionsV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetApiextensionsV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetApiextensionsV1ApiresourcesError.Create(response, ct);
}
