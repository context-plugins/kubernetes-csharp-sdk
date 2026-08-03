using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoordinationV1LeaseForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoordinationV1LeaseForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoordinationV1LeaseForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoordinationV1LeaseForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoordinationV1LeaseForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoordinationV1LeaseForAllNamespacesErrorResponse : IErrorResponse<ListCoordinationV1LeaseForAllNamespacesError>
{
    public static ListCoordinationV1LeaseForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoordinationV1LeaseForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoordinationV1LeaseForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoordinationV1LeaseForAllNamespacesError.Create(response, ct);
}
