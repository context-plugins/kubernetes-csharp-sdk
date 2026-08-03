using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNodeV1RuntimeClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNodeV1RuntimeClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNodeV1RuntimeClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNodeV1RuntimeClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNodeV1RuntimeClassError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNodeV1RuntimeClassErrorResponse : IErrorResponse<DeleteNodeV1RuntimeClassError>
{
    public static DeleteNodeV1RuntimeClassErrorResponse Instance { get; } = new();

    private DeleteNodeV1RuntimeClassErrorResponse()
    {
    }

    public Task<DeleteNodeV1RuntimeClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNodeV1RuntimeClassError.Create(response, ct);
}
