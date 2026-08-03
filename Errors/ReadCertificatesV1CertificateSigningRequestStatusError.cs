using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCertificatesV1CertificateSigningRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCertificatesV1CertificateSigningRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCertificatesV1CertificateSigningRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCertificatesV1CertificateSigningRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCertificatesV1CertificateSigningRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCertificatesV1CertificateSigningRequestStatusErrorResponse : IErrorResponse<ReadCertificatesV1CertificateSigningRequestStatusError>
{
    public static ReadCertificatesV1CertificateSigningRequestStatusErrorResponse Instance { get; } = new();

    private ReadCertificatesV1CertificateSigningRequestStatusErrorResponse()
    {
    }

    public Task<ReadCertificatesV1CertificateSigningRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCertificatesV1CertificateSigningRequestStatusError.Create(response, ct);
}
