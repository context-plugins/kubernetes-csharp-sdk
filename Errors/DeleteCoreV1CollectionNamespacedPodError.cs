using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1CollectionNamespacedPodError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1CollectionNamespacedPodError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1CollectionNamespacedPodError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1CollectionNamespacedPodError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1CollectionNamespacedPodError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1CollectionNamespacedPodErrorResponse : IErrorResponse<DeleteCoreV1CollectionNamespacedPodError>
{
    public static DeleteCoreV1CollectionNamespacedPodErrorResponse Instance { get; } = new();

    private DeleteCoreV1CollectionNamespacedPodErrorResponse()
    {
    }

    public Task<DeleteCoreV1CollectionNamespacedPodError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1CollectionNamespacedPodError.Create(response, ct);
}
