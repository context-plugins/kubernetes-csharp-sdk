using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCertificatesV1ClusterTrustBundleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCertificatesV1ClusterTrustBundleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCertificatesV1ClusterTrustBundleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCertificatesV1ClusterTrustBundleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCertificatesV1ClusterTrustBundleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCertificatesV1ClusterTrustBundleErrorResponse : IErrorResponse<CreateCertificatesV1ClusterTrustBundleError>
{
    public static CreateCertificatesV1ClusterTrustBundleErrorResponse Instance { get; } = new();

    private CreateCertificatesV1ClusterTrustBundleErrorResponse()
    {
    }

    public Task<CreateCertificatesV1ClusterTrustBundleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCertificatesV1ClusterTrustBundleError.Create(response, ct);
}
