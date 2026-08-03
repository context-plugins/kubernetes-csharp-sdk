using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class GetAdmissionregistrationApigroupError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetAdmissionregistrationApigroupError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetAdmissionregistrationApigroupError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetAdmissionregistrationApigroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<GetAdmissionregistrationApigroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAdmissionregistrationApigroupErrorResponse : IErrorResponse<GetAdmissionregistrationApigroupError>
{
    public static GetAdmissionregistrationApigroupErrorResponse Instance { get; } = new();

    private GetAdmissionregistrationApigroupErrorResponse()
    {
    }

    public Task<GetAdmissionregistrationApigroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAdmissionregistrationApigroupError.Create(response, ct);
}
