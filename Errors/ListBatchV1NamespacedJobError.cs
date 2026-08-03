using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListBatchV1NamespacedJobErrorResponse : IErrorResponse<ListBatchV1NamespacedJobError>
{
    public static ListBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private ListBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<ListBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListBatchV1NamespacedJobError.Create(response, ct);
}
