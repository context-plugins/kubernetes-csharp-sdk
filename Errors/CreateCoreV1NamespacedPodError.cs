using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedPodError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedPodErrorResponse : IErrorResponse<CreateCoreV1NamespacedPodError>
{
    public static CreateCoreV1NamespacedPodErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedPodErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedPodError.Create(response, ct);
}
