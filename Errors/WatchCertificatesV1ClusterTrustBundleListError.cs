using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class WatchCertificatesV1ClusterTrustBundleListError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WatchCertificatesV1ClusterTrustBundleListError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WatchCertificatesV1ClusterTrustBundleListError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static WatchCertificatesV1ClusterTrustBundleListError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<WatchCertificatesV1ClusterTrustBundleListError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WatchCertificatesV1ClusterTrustBundleListErrorResponse : IErrorResponse<WatchCertificatesV1ClusterTrustBundleListError>
{
    public static WatchCertificatesV1ClusterTrustBundleListErrorResponse Instance { get; } = new();

    private WatchCertificatesV1ClusterTrustBundleListErrorResponse()
    {
    }

    public Task<WatchCertificatesV1ClusterTrustBundleListError> Map(HttpResponseMessage response,
        CancellationToken ct) => WatchCertificatesV1ClusterTrustBundleListError.Create(response, ct);
}
