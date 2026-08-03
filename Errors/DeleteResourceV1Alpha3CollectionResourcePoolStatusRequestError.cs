using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestErrorResponse : IErrorResponse<DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError>
{
    public static DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestErrorResponse Instance { get; } = new();

    private DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestErrorResponse()
    {
    }

    public Task<DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteResourceV1Alpha3CollectionResourcePoolStatusRequestError.Create(response, ct);
}
