using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchEventsV1NamespacedEventErrorResponse : IErrorResponse<PatchEventsV1NamespacedEventError>
{
    public static PatchEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private PatchEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<PatchEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchEventsV1NamespacedEventError.Create(response, ct);
}
