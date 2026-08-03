using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListBatchV1CronJobForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListBatchV1CronJobForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListBatchV1CronJobForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListBatchV1CronJobForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListBatchV1CronJobForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListBatchV1CronJobForAllNamespacesErrorResponse : IErrorResponse<ListBatchV1CronJobForAllNamespacesError>
{
    public static ListBatchV1CronJobForAllNamespacesErrorResponse Instance { get; } = new();

    private ListBatchV1CronJobForAllNamespacesErrorResponse()
    {
    }

    public Task<ListBatchV1CronJobForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListBatchV1CronJobForAllNamespacesError.Create(response, ct);
}
