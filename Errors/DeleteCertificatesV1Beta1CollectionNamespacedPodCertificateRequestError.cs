using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestErrorResponse : IErrorResponse<DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError>
{
    public static DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestErrorResponse Instance { get; } = new();

    private DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestErrorResponse()
    {
    }

    public Task<DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteCertificatesV1Beta1CollectionNamespacedPodCertificateRequestError.Create(response, ct);
}
