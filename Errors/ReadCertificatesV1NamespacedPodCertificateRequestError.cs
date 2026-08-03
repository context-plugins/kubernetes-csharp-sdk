using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCertificatesV1NamespacedPodCertificateRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCertificatesV1NamespacedPodCertificateRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCertificatesV1NamespacedPodCertificateRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCertificatesV1NamespacedPodCertificateRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCertificatesV1NamespacedPodCertificateRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCertificatesV1NamespacedPodCertificateRequestErrorResponse : IErrorResponse<ReadCertificatesV1NamespacedPodCertificateRequestError>
{
    public static ReadCertificatesV1NamespacedPodCertificateRequestErrorResponse Instance { get; } = new();

    private ReadCertificatesV1NamespacedPodCertificateRequestErrorResponse()
    {
    }

    public Task<ReadCertificatesV1NamespacedPodCertificateRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadCertificatesV1NamespacedPodCertificateRequestError.Create(response, ct);
}
