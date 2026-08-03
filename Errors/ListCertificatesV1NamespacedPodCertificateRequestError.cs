using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCertificatesV1NamespacedPodCertificateRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCertificatesV1NamespacedPodCertificateRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCertificatesV1NamespacedPodCertificateRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCertificatesV1NamespacedPodCertificateRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCertificatesV1NamespacedPodCertificateRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCertificatesV1NamespacedPodCertificateRequestErrorResponse : IErrorResponse<ListCertificatesV1NamespacedPodCertificateRequestError>
{
    public static ListCertificatesV1NamespacedPodCertificateRequestErrorResponse Instance { get; } = new();

    private ListCertificatesV1NamespacedPodCertificateRequestErrorResponse()
    {
    }

    public Task<ListCertificatesV1NamespacedPodCertificateRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCertificatesV1NamespacedPodCertificateRequestError.Create(response, ct);
}
