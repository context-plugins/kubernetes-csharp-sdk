using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1ResourceQuotaForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1ResourceQuotaForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1ResourceQuotaForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1ResourceQuotaForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1ResourceQuotaForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1ResourceQuotaForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1ResourceQuotaForAllNamespacesError>
{
    public static ListCoreV1ResourceQuotaForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1ResourceQuotaForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1ResourceQuotaForAllNamespacesError> Map(HttpResponseMessage response,
        CancellationToken ct) => ListCoreV1ResourceQuotaForAllNamespacesError.Create(response, ct);
}
