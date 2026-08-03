using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCertificatesV1NamespacedPodCertificateRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCertificatesV1NamespacedPodCertificateRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCertificatesV1NamespacedPodCertificateRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCertificatesV1NamespacedPodCertificateRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCertificatesV1NamespacedPodCertificateRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCertificatesV1NamespacedPodCertificateRequestErrorResponse : IErrorResponse<CreateCertificatesV1NamespacedPodCertificateRequestError>
{
    public static CreateCertificatesV1NamespacedPodCertificateRequestErrorResponse Instance { get; } = new();

    private CreateCertificatesV1NamespacedPodCertificateRequestErrorResponse()
    {
    }

    public Task<CreateCertificatesV1NamespacedPodCertificateRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCertificatesV1NamespacedPodCertificateRequestError.Create(response, ct);
}
