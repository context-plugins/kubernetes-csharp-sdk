using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetApiregistrationV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetApiregistrationV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetApiregistrationV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetApiregistrationV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetApiregistrationV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetApiregistrationV1ApiresourcesErrorResponse : IErrorResponse<GetApiregistrationV1ApiresourcesError>
{
    public static GetApiregistrationV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetApiregistrationV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetApiregistrationV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetApiregistrationV1ApiresourcesError.Create(response, ct);
}
