using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCertificatesV1Beta1NamespacedPodCertificateRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCertificatesV1Beta1NamespacedPodCertificateRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCertificatesV1Beta1NamespacedPodCertificateRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCertificatesV1Beta1NamespacedPodCertificateRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCertificatesV1Beta1NamespacedPodCertificateRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCertificatesV1Beta1NamespacedPodCertificateRequestErrorResponse : IErrorResponse<PatchCertificatesV1Beta1NamespacedPodCertificateRequestError>
{
    public static PatchCertificatesV1Beta1NamespacedPodCertificateRequestErrorResponse Instance { get; } = new();

    private PatchCertificatesV1Beta1NamespacedPodCertificateRequestErrorResponse()
    {
    }

    public Task<PatchCertificatesV1Beta1NamespacedPodCertificateRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchCertificatesV1Beta1NamespacedPodCertificateRequestError.Create(response, ct);
}
