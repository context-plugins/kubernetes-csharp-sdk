using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCertificatesV1CertificateSigningRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCertificatesV1CertificateSigningRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCertificatesV1CertificateSigningRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCertificatesV1CertificateSigningRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCertificatesV1CertificateSigningRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCertificatesV1CertificateSigningRequestErrorResponse : IErrorResponse<ListCertificatesV1CertificateSigningRequestError>
{
    public static ListCertificatesV1CertificateSigningRequestErrorResponse Instance { get; } = new();

    private ListCertificatesV1CertificateSigningRequestErrorResponse()
    {
    }

    public Task<ListCertificatesV1CertificateSigningRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCertificatesV1CertificateSigningRequestError.Create(response, ct);
}
