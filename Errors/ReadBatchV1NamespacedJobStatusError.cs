using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadBatchV1NamespacedJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadBatchV1NamespacedJobStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadBatchV1NamespacedJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadBatchV1NamespacedJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadBatchV1NamespacedJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadBatchV1NamespacedJobStatusErrorResponse : IErrorResponse<ReadBatchV1NamespacedJobStatusError>
{
    public static ReadBatchV1NamespacedJobStatusErrorResponse Instance { get; } = new();

    private ReadBatchV1NamespacedJobStatusErrorResponse()
    {
    }

    public Task<ReadBatchV1NamespacedJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadBatchV1NamespacedJobStatusError.Create(response, ct);
}
