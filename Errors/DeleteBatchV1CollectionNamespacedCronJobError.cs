using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteBatchV1CollectionNamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteBatchV1CollectionNamespacedCronJobError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteBatchV1CollectionNamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteBatchV1CollectionNamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteBatchV1CollectionNamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteBatchV1CollectionNamespacedCronJobErrorResponse : IErrorResponse<DeleteBatchV1CollectionNamespacedCronJobError>
{
    public static DeleteBatchV1CollectionNamespacedCronJobErrorResponse Instance { get; } = new();

    private DeleteBatchV1CollectionNamespacedCronJobErrorResponse()
    {
    }

    public Task<DeleteBatchV1CollectionNamespacedCronJobError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteBatchV1CollectionNamespacedCronJobError.Create(response, ct);
}
