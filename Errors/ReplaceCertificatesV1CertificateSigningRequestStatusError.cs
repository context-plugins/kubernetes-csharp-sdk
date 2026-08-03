using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCertificatesV1CertificateSigningRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCertificatesV1CertificateSigningRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCertificatesV1CertificateSigningRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCertificatesV1CertificateSigningRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCertificatesV1CertificateSigningRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCertificatesV1CertificateSigningRequestStatusErrorResponse : IErrorResponse<ReplaceCertificatesV1CertificateSigningRequestStatusError>
{
    public static ReplaceCertificatesV1CertificateSigningRequestStatusErrorResponse Instance { get; } = new();

    private ReplaceCertificatesV1CertificateSigningRequestStatusErrorResponse()
    {
    }

    public Task<ReplaceCertificatesV1CertificateSigningRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCertificatesV1CertificateSigningRequestStatusError.Create(response, ct);
}
