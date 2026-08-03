using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteLifecycleV1Alpha1CollectionNamespacedEvictionErrorResponse : IErrorResponse<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError>
{
    public static DeleteLifecycleV1Alpha1CollectionNamespacedEvictionErrorResponse Instance { get; } = new();

    private DeleteLifecycleV1Alpha1CollectionNamespacedEvictionErrorResponse()
    {
    }

    public Task<DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteLifecycleV1Alpha1CollectionNamespacedEvictionError.Create(response, ct);
}
