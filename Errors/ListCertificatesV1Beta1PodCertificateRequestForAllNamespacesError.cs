using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesErrorResponse : IErrorResponse<ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError>
{
    public static ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        ListCertificatesV1Beta1PodCertificateRequestForAllNamespacesError.Create(response, ct);
}
