using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1EventForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1EventForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1EventForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1EventForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1EventForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1EventForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1EventForAllNamespacesError>
{
    public static ListCoreV1EventForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1EventForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1EventForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1EventForAllNamespacesError.Create(response, ct);
}
