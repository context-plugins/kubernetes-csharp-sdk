using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCertificatesV1CertificateSigningRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCertificatesV1CertificateSigningRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCertificatesV1CertificateSigningRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCertificatesV1CertificateSigningRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCertificatesV1CertificateSigningRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCertificatesV1CertificateSigningRequestErrorResponse : IErrorResponse<ReadCertificatesV1CertificateSigningRequestError>
{
    public static ReadCertificatesV1CertificateSigningRequestErrorResponse Instance { get; } = new();

    private ReadCertificatesV1CertificateSigningRequestErrorResponse()
    {
    }

    public Task<ReadCertificatesV1CertificateSigningRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCertificatesV1CertificateSigningRequestError.Create(response, ct);
}
