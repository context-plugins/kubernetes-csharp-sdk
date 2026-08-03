using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCertificatesV1ClusterTrustBundleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCertificatesV1ClusterTrustBundleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCertificatesV1ClusterTrustBundleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCertificatesV1ClusterTrustBundleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCertificatesV1ClusterTrustBundleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCertificatesV1ClusterTrustBundleErrorResponse : IErrorResponse<PatchCertificatesV1ClusterTrustBundleError>
{
    public static PatchCertificatesV1ClusterTrustBundleErrorResponse Instance { get; } = new();

    private PatchCertificatesV1ClusterTrustBundleErrorResponse()
    {
    }

    public Task<PatchCertificatesV1ClusterTrustBundleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCertificatesV1ClusterTrustBundleError.Create(response, ct);
}
