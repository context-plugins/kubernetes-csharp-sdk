using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCertificatesV1ApiresourcesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCertificatesV1ApiresourcesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCertificatesV1ApiresourcesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCertificatesV1ApiresourcesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCertificatesV1ApiresourcesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCertificatesV1ApiresourcesErrorResponse : IErrorResponse<GetCertificatesV1ApiresourcesError>
{
    public static GetCertificatesV1ApiresourcesErrorResponse Instance { get; } = new();

    private GetCertificatesV1ApiresourcesErrorResponse()
    {
    }

    public Task<GetCertificatesV1ApiresourcesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCertificatesV1ApiresourcesError.Create(response, ct);
}
