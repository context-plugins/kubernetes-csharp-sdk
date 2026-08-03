using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedPodEvictionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedPodEvictionError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedPodEvictionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedPodEvictionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedPodEvictionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedPodEvictionErrorResponse : IErrorResponse<CreateCoreV1NamespacedPodEvictionError>
{
    public static CreateCoreV1NamespacedPodEvictionErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedPodEvictionErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedPodEvictionError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedPodEvictionError.Create(response, ct);
}
