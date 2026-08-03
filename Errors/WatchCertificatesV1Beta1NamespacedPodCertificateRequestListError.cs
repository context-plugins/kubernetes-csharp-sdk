using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCertificatesV1Beta1NamespacedPodCertificateRequestListErrorResponse : IErrorResponse<WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError>
{
    public static WatchCertificatesV1Beta1NamespacedPodCertificateRequestListErrorResponse Instance { get; } = new();

    private WatchCertificatesV1Beta1NamespacedPodCertificateRequestListErrorResponse()
    {
    }

    public Task<WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        WatchCertificatesV1Beta1NamespacedPodCertificateRequestListError.Create(response, ct);
}
