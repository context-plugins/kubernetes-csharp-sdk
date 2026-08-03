using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCertificatesV1CertificateSigningRequestListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCertificatesV1CertificateSigningRequestListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCertificatesV1CertificateSigningRequestListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCertificatesV1CertificateSigningRequestListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCertificatesV1CertificateSigningRequestListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCertificatesV1CertificateSigningRequestListErrorResponse : IErrorResponse<WatchCertificatesV1CertificateSigningRequestListError>
{
    public static WatchCertificatesV1CertificateSigningRequestListErrorResponse Instance { get; } = new();

    private WatchCertificatesV1CertificateSigningRequestListErrorResponse()
    {
    }

    public Task<WatchCertificatesV1CertificateSigningRequestListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCertificatesV1CertificateSigningRequestListError.Create(response, ct);
}
