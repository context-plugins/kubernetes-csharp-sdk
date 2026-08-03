using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1LimitRangeForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1LimitRangeForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1LimitRangeForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1LimitRangeForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1LimitRangeForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1LimitRangeForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1LimitRangeForAllNamespacesError>
{
    public static ListCoreV1LimitRangeForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1LimitRangeForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1LimitRangeForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1LimitRangeForAllNamespacesError.Create(response, ct);
}
