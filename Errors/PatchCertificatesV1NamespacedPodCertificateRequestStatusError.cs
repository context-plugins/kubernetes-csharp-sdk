using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCertificatesV1NamespacedPodCertificateRequestStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCertificatesV1NamespacedPodCertificateRequestStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCertificatesV1NamespacedPodCertificateRequestStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCertificatesV1NamespacedPodCertificateRequestStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCertificatesV1NamespacedPodCertificateRequestStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCertificatesV1NamespacedPodCertificateRequestStatusErrorResponse : IErrorResponse<PatchCertificatesV1NamespacedPodCertificateRequestStatusError>
{
    public static PatchCertificatesV1NamespacedPodCertificateRequestStatusErrorResponse Instance { get; } = new();

    private PatchCertificatesV1NamespacedPodCertificateRequestStatusErrorResponse()
    {
    }

    public Task<PatchCertificatesV1NamespacedPodCertificateRequestStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        PatchCertificatesV1NamespacedPodCertificateRequestStatusError.Create(response, ct);
}
