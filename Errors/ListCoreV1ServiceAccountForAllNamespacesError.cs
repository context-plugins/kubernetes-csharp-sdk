using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1ServiceAccountForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1ServiceAccountForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1ServiceAccountForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1ServiceAccountForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1ServiceAccountForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1ServiceAccountForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1ServiceAccountForAllNamespacesError>
{
    public static ListCoreV1ServiceAccountForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1ServiceAccountForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1ServiceAccountForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1ServiceAccountForAllNamespacesError.Create(response, ct);
}
