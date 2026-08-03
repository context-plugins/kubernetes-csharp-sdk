using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCertificatesV1CertificateSigningRequestApprovalError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCertificatesV1CertificateSigningRequestApprovalError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCertificatesV1CertificateSigningRequestApprovalError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCertificatesV1CertificateSigningRequestApprovalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCertificatesV1CertificateSigningRequestApprovalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCertificatesV1CertificateSigningRequestApprovalErrorResponse : IErrorResponse<PatchCertificatesV1CertificateSigningRequestApprovalError>
{
    public static PatchCertificatesV1CertificateSigningRequestApprovalErrorResponse Instance { get; } = new();

    private PatchCertificatesV1CertificateSigningRequestApprovalErrorResponse()
    {
    }

    public Task<PatchCertificatesV1CertificateSigningRequestApprovalError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCertificatesV1CertificateSigningRequestApprovalError.Create(response, ct);
}
