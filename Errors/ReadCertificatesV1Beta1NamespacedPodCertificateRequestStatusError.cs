using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusErrorResponse : IErrorResponse<ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError>
{
    public static ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusErrorResponse Instance { get; } = new();

    private ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusErrorResponse()
    {
    }

    public Task<ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ReadCertificatesV1Beta1NamespacedPodCertificateRequestStatusError.Create(response, ct);
}
