using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetCertificatesApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCertificatesApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCertificatesApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetCertificatesApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetCertificatesApigroupError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetCertificatesApigroupErrorResponse : IErrorResponse<GetCertificatesApigroupError>
{
    public static GetCertificatesApigroupErrorResponse Instance { get; } = new();

    private GetCertificatesApigroupErrorResponse()
    {
    }

    public Task<GetCertificatesApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetCertificatesApigroupError.Create(response, ct);
}
