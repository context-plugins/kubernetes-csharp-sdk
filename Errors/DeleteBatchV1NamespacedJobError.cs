using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteBatchV1NamespacedJobErrorResponse : IErrorResponse<DeleteBatchV1NamespacedJobError>
{
    public static DeleteBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private DeleteBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<DeleteBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteBatchV1NamespacedJobError.Create(response, ct);
}
