using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteBatchV1NamespacedCronJobErrorResponse : IErrorResponse<DeleteBatchV1NamespacedCronJobError>
{
    public static DeleteBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private DeleteBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<DeleteBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteBatchV1NamespacedCronJobError.Create(response, ct);
}
