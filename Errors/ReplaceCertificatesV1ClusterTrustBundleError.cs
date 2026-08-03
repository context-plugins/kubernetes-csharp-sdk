using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCertificatesV1ClusterTrustBundleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCertificatesV1ClusterTrustBundleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCertificatesV1ClusterTrustBundleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCertificatesV1ClusterTrustBundleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCertificatesV1ClusterTrustBundleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCertificatesV1ClusterTrustBundleErrorResponse : IErrorResponse<ReplaceCertificatesV1ClusterTrustBundleError>
{
    public static ReplaceCertificatesV1ClusterTrustBundleErrorResponse Instance { get; } = new();

    private ReplaceCertificatesV1ClusterTrustBundleErrorResponse()
    {
    }

    public Task<ReplaceCertificatesV1ClusterTrustBundleError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCertificatesV1ClusterTrustBundleError.Create(response, ct);
}
