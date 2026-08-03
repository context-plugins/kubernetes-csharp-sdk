using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateEventsV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateEventsV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateEventsV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateEventsV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateEventsV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateEventsV1NamespacedEventErrorResponse : IErrorResponse<CreateEventsV1NamespacedEventError>
{
    public static CreateEventsV1NamespacedEventErrorResponse Instance { get; } = new();

    private CreateEventsV1NamespacedEventErrorResponse()
    {
    }

    public Task<CreateEventsV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateEventsV1NamespacedEventError.Create(response, ct);
}
