using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteApiregistrationV1CollectionApiserviceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteApiregistrationV1CollectionApiserviceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteApiregistrationV1CollectionApiserviceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteApiregistrationV1CollectionApiserviceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteApiregistrationV1CollectionApiserviceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteApiregistrationV1CollectionApiserviceErrorResponse : IErrorResponse<DeleteApiregistrationV1CollectionApiserviceError>
{
    public static DeleteApiregistrationV1CollectionApiserviceErrorResponse Instance { get; } = new();

    private DeleteApiregistrationV1CollectionApiserviceErrorResponse()
    {
    }

    public Task<DeleteApiregistrationV1CollectionApiserviceError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteApiregistrationV1CollectionApiserviceError.Create(response, ct);
}
