using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteApiregistrationV1ApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteApiregistrationV1ApiserviceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteApiregistrationV1ApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteApiregistrationV1ApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteApiregistrationV1ApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteApiregistrationV1ApiserviceErrorResponse : IErrorResponse<DeleteApiregistrationV1ApiserviceError>
{
    public static DeleteApiregistrationV1ApiserviceErrorResponse Instance { get; } = new();

    private DeleteApiregistrationV1ApiserviceErrorResponse()
    {
    }

    public Task<DeleteApiregistrationV1ApiserviceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteApiregistrationV1ApiserviceError.Create(response, ct);
}
