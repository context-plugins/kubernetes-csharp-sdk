using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetServiceAccountIssuerOpenIdconfigurationError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetServiceAccountIssuerOpenIdconfigurationError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetServiceAccountIssuerOpenIdconfigurationError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetServiceAccountIssuerOpenIdconfigurationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetServiceAccountIssuerOpenIdconfigurationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetServiceAccountIssuerOpenIdconfigurationErrorResponse : IErrorResponse<GetServiceAccountIssuerOpenIdconfigurationError>
{
    public static GetServiceAccountIssuerOpenIdconfigurationErrorResponse Instance { get; } = new();

    private GetServiceAccountIssuerOpenIdconfigurationErrorResponse()
    {
    }

    public Task<GetServiceAccountIssuerOpenIdconfigurationError> Map(HttpResponseMessage response,
        CancellationToken ct) => GetServiceAccountIssuerOpenIdconfigurationError.Create(response, ct);
}
