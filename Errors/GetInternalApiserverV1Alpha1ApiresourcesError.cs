using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetInternalApiserverV1Alpha1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetInternalApiserverV1Alpha1ApiresourcesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetInternalApiserverV1Alpha1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetInternalApiserverV1Alpha1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetInternalApiserverV1Alpha1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetInternalApiserverV1Alpha1ApiresourcesErrorResponse : IErrorResponse<GetInternalApiserverV1Alpha1ApiresourcesError>
{
    public static GetInternalApiserverV1Alpha1ApiresourcesErrorResponse Instance { get; } = new();

    private GetInternalApiserverV1Alpha1ApiresourcesErrorResponse()
    {
    }

    public Task<GetInternalApiserverV1Alpha1ApiresourcesError> Map(HttpResponseMessage response,
        CancellationToken ct) => GetInternalApiserverV1Alpha1ApiresourcesError.Create(response, ct);
}
