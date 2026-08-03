using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1ResourceSliceError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1ResourceSliceError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1ResourceSliceError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1ResourceSliceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1ResourceSliceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1ResourceSliceErrorResponse : IErrorResponse<DeleteResourceV1ResourceSliceError>
{
    public static DeleteResourceV1ResourceSliceErrorResponse Instance { get; } = new();

    private DeleteResourceV1ResourceSliceErrorResponse()
    {
    }

    public Task<DeleteResourceV1ResourceSliceError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteResourceV1ResourceSliceError.Create(response, ct);
}
