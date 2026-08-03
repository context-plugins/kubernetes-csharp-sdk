using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1ServiceForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1ServiceForAllNamespacesError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1ServiceForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1ServiceForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1ServiceForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1ServiceForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1ServiceForAllNamespacesError>
{
    public static ListCoreV1ServiceForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1ServiceForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1ServiceForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1ServiceForAllNamespacesError.Create(response, ct);
}
