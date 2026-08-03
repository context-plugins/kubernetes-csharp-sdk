using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta2CollectionResourceSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta2CollectionResourceSliceError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta2CollectionResourceSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta2CollectionResourceSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta2CollectionResourceSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta2CollectionResourceSliceErrorResponse : IErrorResponse<DeleteResourceV1Beta2CollectionResourceSliceError>
{
    public static DeleteResourceV1Beta2CollectionResourceSliceErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta2CollectionResourceSliceErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta2CollectionResourceSliceError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteResourceV1Beta2CollectionResourceSliceError.Create(response, ct);
}
