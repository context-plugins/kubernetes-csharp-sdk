using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCertificatesV1CollectionCertificateSigningRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCertificatesV1CollectionCertificateSigningRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCertificatesV1CollectionCertificateSigningRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCertificatesV1CollectionCertificateSigningRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCertificatesV1CollectionCertificateSigningRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCertificatesV1CollectionCertificateSigningRequestErrorResponse : IErrorResponse<DeleteCertificatesV1CollectionCertificateSigningRequestError>
{
    public static DeleteCertificatesV1CollectionCertificateSigningRequestErrorResponse Instance { get; } = new();

    private DeleteCertificatesV1CollectionCertificateSigningRequestErrorResponse()
    {
    }

    public Task<DeleteCertificatesV1CollectionCertificateSigningRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteCertificatesV1CollectionCertificateSigningRequestError.Create(response, ct);
}
