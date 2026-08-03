using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteNodeV1CollectionRuntimeClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteNodeV1CollectionRuntimeClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteNodeV1CollectionRuntimeClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteNodeV1CollectionRuntimeClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteNodeV1CollectionRuntimeClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteNodeV1CollectionRuntimeClassErrorResponse : IErrorResponse<DeleteNodeV1CollectionRuntimeClassError>
{
    public static DeleteNodeV1CollectionRuntimeClassErrorResponse Instance { get; } = new();

    private DeleteNodeV1CollectionRuntimeClassErrorResponse()
    {
    }

    public Task<DeleteNodeV1CollectionRuntimeClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteNodeV1CollectionRuntimeClassError.Create(response, ct);
}
