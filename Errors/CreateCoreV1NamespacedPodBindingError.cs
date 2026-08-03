using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedPodBindingError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedPodBindingError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedPodBindingError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedPodBindingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedPodBindingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedPodBindingErrorResponse : IErrorResponse<CreateCoreV1NamespacedPodBindingError>
{
    public static CreateCoreV1NamespacedPodBindingErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedPodBindingErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedPodBindingError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedPodBindingError.Create(response, ct);
}
