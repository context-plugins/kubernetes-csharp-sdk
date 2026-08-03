using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListBatchV1JobForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListBatchV1JobForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListBatchV1JobForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListBatchV1JobForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListBatchV1JobForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListBatchV1JobForAllNamespacesErrorResponse : IErrorResponse<ListBatchV1JobForAllNamespacesError>
{
    public static ListBatchV1JobForAllNamespacesErrorResponse Instance { get; } = new();

    private ListBatchV1JobForAllNamespacesErrorResponse()
    {
    }

    public Task<ListBatchV1JobForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListBatchV1JobForAllNamespacesError.Create(response, ct);
}
