using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCertificatesV1CertificateSigningRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCertificatesV1CertificateSigningRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCertificatesV1CertificateSigningRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCertificatesV1CertificateSigningRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCertificatesV1CertificateSigningRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCertificatesV1CertificateSigningRequestErrorResponse : IErrorResponse<ReplaceCertificatesV1CertificateSigningRequestError>
{
    public static ReplaceCertificatesV1CertificateSigningRequestErrorResponse Instance { get; } = new();

    private ReplaceCertificatesV1CertificateSigningRequestErrorResponse()
    {
    }

    public Task<ReplaceCertificatesV1CertificateSigningRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCertificatesV1CertificateSigningRequestError.Create(response, ct);
}
