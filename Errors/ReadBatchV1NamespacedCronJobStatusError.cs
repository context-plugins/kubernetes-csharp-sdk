using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadBatchV1NamespacedCronJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadBatchV1NamespacedCronJobStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadBatchV1NamespacedCronJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadBatchV1NamespacedCronJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadBatchV1NamespacedCronJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadBatchV1NamespacedCronJobStatusErrorResponse : IErrorResponse<ReadBatchV1NamespacedCronJobStatusError>
{
    public static ReadBatchV1NamespacedCronJobStatusErrorResponse Instance { get; } = new();

    private ReadBatchV1NamespacedCronJobStatusErrorResponse()
    {
    }

    public Task<ReadBatchV1NamespacedCronJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadBatchV1NamespacedCronJobStatusError.Create(response, ct);
}
