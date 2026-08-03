using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadBatchV1NamespacedCronJobErrorResponse : IErrorResponse<ReadBatchV1NamespacedCronJobError>
{
    public static ReadBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private ReadBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<ReadBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadBatchV1NamespacedCronJobError.Create(response, ct);
}
