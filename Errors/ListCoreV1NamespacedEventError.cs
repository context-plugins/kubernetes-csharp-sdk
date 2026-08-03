using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedEventError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedEventErrorResponse : IErrorResponse<ListCoreV1NamespacedEventError>
{
    public static ListCoreV1NamespacedEventErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedEventErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedEventError.Create(response, ct);
}
