using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCertificatesV1CertificateSigningRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCertificatesV1CertificateSigningRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCertificatesV1CertificateSigningRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCertificatesV1CertificateSigningRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCertificatesV1CertificateSigningRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCertificatesV1CertificateSigningRequestStatusErrorResponse : IErrorResponse<PatchCertificatesV1CertificateSigningRequestStatusError>
{
    public static PatchCertificatesV1CertificateSigningRequestStatusErrorResponse Instance { get; } = new();

    private PatchCertificatesV1CertificateSigningRequestStatusErrorResponse()
    {
    }

    public Task<PatchCertificatesV1CertificateSigningRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchCertificatesV1CertificateSigningRequestStatusError.Create(response, ct);
}
