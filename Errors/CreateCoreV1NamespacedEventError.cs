using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedEventError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedEventErrorResponse : IErrorResponse<CreateCoreV1NamespacedEventError>
{
    public static CreateCoreV1NamespacedEventErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedEventErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedEventError.Create(response, ct);
}
