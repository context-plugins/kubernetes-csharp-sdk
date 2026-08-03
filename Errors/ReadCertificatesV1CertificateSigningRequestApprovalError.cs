using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCertificatesV1CertificateSigningRequestApprovalError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCertificatesV1CertificateSigningRequestApprovalError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCertificatesV1CertificateSigningRequestApprovalError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCertificatesV1CertificateSigningRequestApprovalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCertificatesV1CertificateSigningRequestApprovalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCertificatesV1CertificateSigningRequestApprovalErrorResponse : IErrorResponse<ReadCertificatesV1CertificateSigningRequestApprovalError>
{
    public static ReadCertificatesV1CertificateSigningRequestApprovalErrorResponse Instance { get; } = new();

    private ReadCertificatesV1CertificateSigningRequestApprovalErrorResponse()
    {
    }

    public Task<ReadCertificatesV1CertificateSigningRequestApprovalError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCertificatesV1CertificateSigningRequestApprovalError.Create(response, ct);
}
