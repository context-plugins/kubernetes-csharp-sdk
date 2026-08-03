using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCertificatesV1CertificateSigningRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCertificatesV1CertificateSigningRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCertificatesV1CertificateSigningRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCertificatesV1CertificateSigningRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCertificatesV1CertificateSigningRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCertificatesV1CertificateSigningRequestErrorResponse : IErrorResponse<CreateCertificatesV1CertificateSigningRequestError>
{
    public static CreateCertificatesV1CertificateSigningRequestErrorResponse Instance { get; } = new();

    private CreateCertificatesV1CertificateSigningRequestErrorResponse()
    {
    }

    public Task<CreateCertificatesV1CertificateSigningRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCertificatesV1CertificateSigningRequestError.Create(response, ct);
}
