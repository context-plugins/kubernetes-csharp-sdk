using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedConfigMapError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedConfigMapError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedConfigMapError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedConfigMapError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedConfigMapError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedConfigMapErrorResponse : IErrorResponse<ListCoreV1NamespacedConfigMapError>
{
    public static ListCoreV1NamespacedConfigMapErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedConfigMapErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedConfigMapError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedConfigMapError.Create(response, ct);
}
