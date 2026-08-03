using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCertificatesV1CertificateSigningRequestApprovalError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCertificatesV1CertificateSigningRequestApprovalError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCertificatesV1CertificateSigningRequestApprovalError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCertificatesV1CertificateSigningRequestApprovalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCertificatesV1CertificateSigningRequestApprovalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCertificatesV1CertificateSigningRequestApprovalErrorResponse : IErrorResponse<ReplaceCertificatesV1CertificateSigningRequestApprovalError>
{
    public static ReplaceCertificatesV1CertificateSigningRequestApprovalErrorResponse Instance { get; } = new();

    private ReplaceCertificatesV1CertificateSigningRequestApprovalErrorResponse()
    {
    }

    public Task<ReplaceCertificatesV1CertificateSigningRequestApprovalError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReplaceCertificatesV1CertificateSigningRequestApprovalError.Create(response, ct);
}
