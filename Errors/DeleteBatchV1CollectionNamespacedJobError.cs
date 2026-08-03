using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteBatchV1CollectionNamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteBatchV1CollectionNamespacedJobError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteBatchV1CollectionNamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteBatchV1CollectionNamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteBatchV1CollectionNamespacedJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteBatchV1CollectionNamespacedJobErrorResponse : IErrorResponse<DeleteBatchV1CollectionNamespacedJobError>
{
    public static DeleteBatchV1CollectionNamespacedJobErrorResponse Instance { get; } = new();

    private DeleteBatchV1CollectionNamespacedJobErrorResponse()
    {
    }

    public Task<DeleteBatchV1CollectionNamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteBatchV1CollectionNamespacedJobError.Create(response, ct);
}
