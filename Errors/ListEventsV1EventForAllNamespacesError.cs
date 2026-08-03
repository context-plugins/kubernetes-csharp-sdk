using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListEventsV1EventForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListEventsV1EventForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListEventsV1EventForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListEventsV1EventForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListEventsV1EventForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListEventsV1EventForAllNamespacesErrorResponse : IErrorResponse<ListEventsV1EventForAllNamespacesError>
{
    public static ListEventsV1EventForAllNamespacesErrorResponse Instance { get; } = new();

    private ListEventsV1EventForAllNamespacesErrorResponse()
    {
    }

    public Task<ListEventsV1EventForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListEventsV1EventForAllNamespacesError.Create(response, ct);
}
