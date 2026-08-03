using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadBatchV1NamespacedJobErrorResponse : IErrorResponse<ReadBatchV1NamespacedJobError>
{
    public static ReadBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private ReadBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<ReadBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadBatchV1NamespacedJobError.Create(response, ct);
}
