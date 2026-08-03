using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedPodError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedPodErrorResponse : IErrorResponse<DeleteCoreV1NamespacedPodError>
{
    public static DeleteCoreV1NamespacedPodErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedPodErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespacedPodError.Create(response, ct);
}
