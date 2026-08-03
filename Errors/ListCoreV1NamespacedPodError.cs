using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedPodError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedPodErrorResponse : IErrorResponse<ListCoreV1NamespacedPodError>
{
    public static ListCoreV1NamespacedPodErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedPodErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedPodError.Create(response, ct);
}
